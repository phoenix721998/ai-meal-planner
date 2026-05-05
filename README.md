# 🍽️ AI Meal Planner

## 📌 Overview

AI Meal Planner is a full-stack application that generates personalized Indian meal plans using AI based on user preferences such as number of days, budget, and diet type.

The application integrates an AI model to dynamically generate structured meal plans and optimizes performance using caching.

---

## 🚀 Features

- Generate meal plans using AI
- Supports vegetarian, non-vegetarian, and vegan diets
- Budget-based recommendations
- Dynamic grocery list generation
- Input validation (frontend + backend)
- In-memory caching to reduce AI calls
- Responsive UI built with Angular

---

## 🏗️ Architecture

```
Angular UI → .NET Web API → AI Service → Response
                         ↓
                    Memory Cache
```

---

## 🔄 How It Works (End-to-End)

1. User enters preferences (days, budget, diet type) in Angular UI
2. Frontend validates input before sending request
3. API receives request and performs backend validation
4. Cache is checked using a normalized key
5. If cache hit → cached response is returned
6. If cache miss → AI service is invoked via OpenRouter
7. AI response is parsed and validated
8. Result is cached for future requests
9. Final structured response is returned to UI

---

## 📂 Project Structure

```
AI Meal Planner/
  backend/        → ASP.NET Core Web API
  frontend/       → Angular application
  docs/           → Screenshots & documentation
  README.md       → Project overview
```

---

## 🛠️ Tech Stack

### Frontend

- Angular (Standalone Components)
- TypeScript
- HTML + CSS

### Backend

- ASP.NET Core Web API
- Dependency Injection
- IMemoryCache

### AI Integration

- OpenRouter API
- Claude Haiku model (optimized for speed and cost)

---

## ⚙️ Setup Instructions

### 🔹 Backend

1. Navigate to backend folder
2. Configure API key in `appsettings.json`:

```json
"OpenRouter": {
  "ApiKey": "YOUR_API_KEY"
}
```

3. Run the project:

```
dotnet run
```

---

### 🔹 Frontend

1. Navigate to Angular project:

```
cd frontend/ai-meal-planner-ui
```

2. Install dependencies:

```
npm install
```

3. Run Angular app:

```
ng serve
```

4. Open in browser:

```
http://localhost:4200
```

---

## 📡 API Endpoint

### POST `/api/MealPlan/generate`

#### Request

```json
{
  "days": 3,
  "budgetPerDay": 200,
  "dietType": "vegetarian"
}
```

#### Response

```json
{
  "success": true,
  "data": {
    "mealPlan": [...],
    "groceryList": [...]
  },
  "error": null
}
```

---

## ✅ Validation Rules

### Backend Validation

- Days: 1–7
- Budget: 50–2000 INR
- DietType: vegetarian / non-vegetarian / vegan

### Frontend Validation

- Real-time validation using Angular
- Prevents invalid API calls

---

## ⚡ Caching Strategy

- Implemented using `IMemoryCache`
- Cache key normalized (case-insensitive, trimmed input)
- Absolute expiration: 10 minutes
- Sliding expiration: 5 minutes

### Benefits

- Reduces repeated AI API calls
- Improves response time
- Optimizes cost

---

## ⚠️ Error Handling

- Handles incomplete or malformed AI responses
- Validates JSON before deserialization
- Logs failures using structured logging
- Returns consistent API error responses

---

## 🔮 Future Improvements

- Redis for distributed caching
- Retry & circuit breaker for AI failures
- Rate limiting for API protection
- Save meal plan history
- Export meal plans (PDF)
- UI improvements (Material UI / Tailwind)
- Add authentication & user profiles

---

## 💡 Key Learnings

- End-to-end AI integration in web applications
- Angular + .NET full-stack architecture
- Designing scalable APIs with validation
- Performance optimization using caching
- Handling unpredictable AI responses

---

## 📸 Screenshots

### UI

![UI](docs/images/ui.png)

### Meal Plan Result

![Result](docs/images/result.png)

---

## 👨‍💻 Author

Gaurav
