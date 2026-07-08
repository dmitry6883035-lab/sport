-- Fix workout distances saved when meters were entered in km fields (value * 1000 too large).
-- Example: 5000 m entered as "5000" in km input → stored as 5000000 instead of 5000.
SET search_path TO sport;

UPDATE workout_activity_items
SET "ValuePlanMeters" = "ValuePlanMeters" / 1000
WHERE "ValuePlanMeters" >= 1000000
  AND "ValuePlanMeters" % 1000 = 0;

UPDATE workout_activity_items
SET "ValueFactMeters" = "ValueFactMeters" / 1000
WHERE "ValueFactMeters" >= 1000000
  AND "ValueFactMeters" % 1000 = 0;
