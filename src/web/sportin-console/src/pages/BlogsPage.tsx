import { useCallback, useEffect, useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Avatar, Box, Chip, CircularProgress, InputAdornment, Paper, Stack, TextField, Typography,
} from '@mui/material';
import SearchIcon from '@mui/icons-material/Search';
import { blogsApi, type BlogPostDto } from '../api/client';
import { colors } from '../theme/colors';

const accents = ['#2f95dc', '#22c55e', '#f97316', '#8b5cf6', '#ec4899', '#14b8a6'];

function accentForId(id: number) {
  return accents[id % accents.length];
}

function formatDate(value: string) {
  return new Date(value).toLocaleDateString('ru-RU', {
    day: 'numeric',
    month: 'short',
    year: 'numeric',
  });
}

function readTime(excerpt: string) {
  const words = excerpt.trim().split(/\s+/).filter(Boolean).length;
  const minutes = Math.max(1, Math.round(words / 180));
  return `${minutes} min read`;
}

export default function BlogsPage() {
  const navigate = useNavigate();
  const [query, setQuery] = useState('');
  const [posts, setPosts] = useState<BlogPostDto[]>([]);
  const [total, setTotal] = useState(0);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async (search: string) => {
    setLoading(true);
    setError(null);
    try {
      const response = await blogsApi.list({
        search: search.trim() || undefined,
        pageSize: 100,
      });
      setPosts(response.data.posts);
      setTotal(response.data.total);
    } catch {
      setError('Не удалось загрузить блоги.');
      setPosts([]);
      setTotal(0);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    const timer = window.setTimeout(() => {
      load(query);
    }, 250);
    return () => window.clearTimeout(timer);
  }, [load, query]);

  const articleLabel = useMemo(() => {
    const count = total || posts.length;
    const mod10 = count % 10;
    const mod100 = count % 100;
    if (mod10 === 1 && mod100 !== 11) return `${count} статья`;
    if (mod10 >= 2 && mod10 <= 4 && (mod100 < 10 || mod100 >= 20)) return `${count} статьи`;
    return `${count} статей`;
  }, [posts.length, total]);

  return (
    <Box sx={{
      minHeight: 'calc(100vh - 56px)',
      px: { xs: 2, md: 4 },
      py: 4,
      background: 'linear-gradient(135deg, #f8fbff 0%, #eef4fb 100%)',
      color: '#0f172a',
    }}>
      <Box sx={{ maxWidth: 1120, mx: 'auto' }}>
        <Paper elevation={0} sx={{
          p: { xs: 3, md: 4 },
          mb: 3,
          borderRadius: 4,
          color: '#fff',
          background: 'linear-gradient(135deg, rgba(15, 23, 42, 0.98), rgba(30, 64, 175, 0.92))',
          boxShadow: '0 24px 60px rgba(15, 23, 42, 0.22)',
        }}>
          <Typography sx={{
            color: '#93c5fd',
            fontSize: 12,
            fontWeight: 800,
            letterSpacing: '0.12em',
            textTransform: 'uppercase',
          }}>
            SportIn.Me Blog
          </Typography>
          <Typography component="h1" sx={{
            mt: 1,
            mb: 1,
            fontSize: { xs: 34, md: 52 },
            lineHeight: 1,
            fontWeight: 820,
            letterSpacing: { xs: -1.4, md: -2.2 },
          }}>
            Записи атлетов и тренеров
          </Typography>
          <Typography sx={{ maxWidth: 650, color: '#cbd5e1', fontSize: 16, lineHeight: 1.6 }}>
            Реальные блоги из базы SportIn.Me: тренировки, старты, фото и заметки.
          </Typography>
        </Paper>
        <Stack direction={{ xs: 'column', md: 'row' }} spacing={2} sx={{ mb: 3, alignItems: { xs: 'stretch', md: 'center' } }}>
          <TextField
            fullWidth
            placeholder="Поиск по блогам"
            value={query}
            onChange={event => setQuery(event.target.value)}
            slotProps={{
              input: {
                startAdornment: (
                  <InputAdornment position="start">
                    <SearchIcon />
                  </InputAdornment>
                ),
              },
            }}
            sx={{
              maxWidth: { md: 420 },
              '& .MuiInputBase-root': {
                borderRadius: 999,
                background: '#fff',
              },
            }}
          />
          <Typography sx={{ color: '#64748b', fontWeight: 700 }}>
            {loading ? 'Загрузка…' : articleLabel}
          </Typography>
        </Stack>
        {loading ? (
          <Box sx={{ display: 'flex', justifyContent: 'center', py: 8 }}>
            <CircularProgress />
          </Box>
        ) : error ? (
          <Paper elevation={0} sx={{ p: 3, borderRadius: 3, background: '#fff' }}>
            <Typography color="error">{error}</Typography>
          </Paper>
        ) : posts.length === 0 ? (
          <Paper elevation={0} sx={{ p: 3, borderRadius: 3, background: '#fff' }}>
            <Typography sx={{ color: '#64748b' }}>Блоги не найдены.</Typography>
          </Paper>
        ) : (
          <Box sx={{
            display: 'grid',
            gridTemplateColumns: 'repeat(auto-fit, minmax(260px, 1fr))',
            gap: 2,
          }}>
            {posts.map(post => (
              <Paper
                key={post.id}
                elevation={0}
                onClick={() => navigate(`/blog/${post.id}`)}
                sx={{
                display: 'flex',
                flexDirection: 'column',
                minHeight: 310,
                p: 2.5,
                border: '1px solid rgba(148, 163, 184, 0.22)',
                borderRadius: 4,
                background: 'rgba(255, 255, 255, 0.9)',
                boxShadow: '0 18px 44px rgba(15, 23, 42, 0.08)',
                cursor: 'pointer',
                transition: 'transform 0.15s ease, box-shadow 0.15s ease',
                '&:hover': {
                  transform: 'translateY(-2px)',
                  boxShadow: '0 22px 48px rgba(15, 23, 42, 0.12)',
                },
              }}>
                {post.coverImageUrl ? (
                  <Box
                    component="img"
                    src={post.coverImageUrl}
                    alt=""
                    sx={{
                      height: 92,
                      mb: 2,
                      borderRadius: 3,
                      width: '100%',
                      objectFit: 'cover',
                      display: 'block',
                    }}
                  />
                ) : (
                  <Box sx={{
                    height: 92,
                    mb: 2,
                    borderRadius: 3,
                    background: `linear-gradient(135deg, ${accentForId(post.id)}, #0f172a)`,
                  }} />
                )}
                <Stack direction="row" spacing={1} sx={{ mb: 1.5, alignItems: 'center' }}>
                  <Chip
                    label={post.isLocked ? 'Закрыта' : 'Блог'}
                    size="small"
                    sx={{ bgcolor: '#e0f2fe', color: '#0369a1', fontWeight: 800 }}
                  />
                  <Typography variant="caption" sx={{ color: '#64748b', fontWeight: 700 }}>
                    {readTime(post.excerpt)}
                  </Typography>
                </Stack>
                <Typography component="h2" sx={{ mb: 1, fontSize: 22, fontWeight: 780, letterSpacing: -0.6 }}>
                  {post.title}
                </Typography>
                <Typography sx={{ flex: 1, color: '#475569', lineHeight: 1.55 }}>
                  {post.excerpt}
                </Typography>
                <Stack direction="row" spacing={1.5} sx={{ mt: 2.5, alignItems: 'center' }}>
                  <Avatar sx={{ width: 34, height: 34, bgcolor: colors.tint, fontSize: 14 }}>
                    {post.author.charAt(0)}
                  </Avatar>
                  <Box>
                    <Typography sx={{ color: '#0f172a', fontSize: 14, fontWeight: 800 }}>{post.author}</Typography>
                    <Typography variant="caption" sx={{ color: '#64748b' }}>{formatDate(post.publishedAt)}</Typography>
                  </Box>
                </Stack>
              </Paper>
            ))}
          </Box>
        )}
      </Box>
    </Box>
  );
}
