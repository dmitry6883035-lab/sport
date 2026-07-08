using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SportInMe.Core.Entities;

namespace SportInMe.Data.Db;

public static class CoachingDemoSeeder
{
    private const string DemoTrainerEmail = "coach@sportin.me";
    private const string DemoTrainerPassword = "coach123";

    public static async Task SeedAsync(AppDbContext db, UserManager<AppUser> userManager)
    {
        if (await db.CoachingCompanies.AnyAsync()) return;

        var athletes = await db.Users
            .Where(u => u.Role == UserRole.Athlete)
            .OrderBy(u => u.DisplayName)
            .Take(4)
            .ToListAsync();
        if (athletes.Count == 0) return;

        var trainers = await db.Users
            .Where(u => u.Role == UserRole.Trainer)
            .OrderBy(u => u.DisplayName)
            .Take(2)
            .ToListAsync();

        if (trainers.Count == 0)
        {
            var demoTrainer = await userManager.FindByEmailAsync(DemoTrainerEmail);
            if (demoTrainer is null)
            {
                demoTrainer = new AppUser
                {
                    Id = Guid.NewGuid(),
                    Email = DemoTrainerEmail,
                    UserName = DemoTrainerEmail,
                    DisplayName = "Demo Coach",
                    Role = UserRole.Trainer,
                    CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(demoTrainer, DemoTrainerPassword);
                if (!result.Succeeded) return;
            }
            trainers.Add(demoTrainer);
        }

        var primaryTrainer = trainers[0];
        foreach (var athlete in athletes)
        {
            if (!await db.UserRelations.AnyAsync(r => r.UserWhoId == primaryTrainer.Id && r.UserForWhomId == athlete.Id))
            {
                db.UserRelations.Add(new UserRelation
                {
                    UserWhoId = primaryTrainer.Id,
                    UserForWhomId = athlete.Id,
                    IsTrainer = true
                });
            }
        }

        if (trainers.Count > 1)
        {
            foreach (var athlete in athletes.Take(2))
            {
                if (!await db.UserRelations.AnyAsync(r => r.UserWhoId == trainers[1].Id && r.UserForWhomId == athlete.Id))
                {
                    db.UserRelations.Add(new UserRelation
                    {
                        UserWhoId = trainers[1].Id,
                        UserForWhomId = athlete.Id,
                        IsTrainer = true
                    });
                }
            }
        }

        var companyId = Guid.NewGuid();
        db.CoachingCompanies.Add(new CoachingCompany
        {
            Id = companyId,
            Name = "SportInMe Demo Team",
            Website = "https://sportin.me",
            Description = "Demo coaching company for roster and calendar navigation."
        });

        db.CoachingCompanyMembers.Add(new CoachingCompanyMember
        {
            Id = Guid.NewGuid(),
            CoachingCompanyId = companyId,
            UserId = primaryTrainer.Id,
            IsAdmin = true,
            IsTrainer = true
        });

        foreach (var trainer in trainers.Skip(1))
        {
            db.CoachingCompanyMembers.Add(new CoachingCompanyMember
            {
                Id = Guid.NewGuid(),
                CoachingCompanyId = companyId,
                UserId = trainer.Id,
                IsTrainer = true
            });
        }

        foreach (var athlete in athletes)
        {
            db.CoachingCompanyMembers.Add(new CoachingCompanyMember
            {
                Id = Guid.NewGuid(),
                CoachingCompanyId = companyId,
                UserId = athlete.Id,
                IsAthlete = true
            });
        }

        await db.SaveChangesAsync();
    }
}
