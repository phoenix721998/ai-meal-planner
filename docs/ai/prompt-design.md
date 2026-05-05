# AI Prompt Design

## Model Used
anthropic/claude-3-haiku

## Goal
Generate structured meal plan JSON for backend consumption

## Prompt Strategy
- Used system message to enforce strict JSON output
- Provided exact schema in user prompt
- Avoided free-form responses

## Observations
- Response is always stringified JSON inside "content"
- Schema consistency achieved after strict prompt
- Free model sometimes inconsistent but manageable

## Final Schema

{
  "mealPlan": [
    {
      "day": number,
      "breakfast": { "dish": string, "calories": number },
      "lunch": { "dish": string, "calories": number },
      "dinner": { "dish": string, "calories": number },
      "totalCalories": number,
      "cost": number
    }
  ],
  "groceryList": [string]
}