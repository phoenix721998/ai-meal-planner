import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { MealPlannerComponent } from './components/meal-planner/meal-planner';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, MealPlannerComponent, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly title = signal('ai-meal-planner-ui');
}
