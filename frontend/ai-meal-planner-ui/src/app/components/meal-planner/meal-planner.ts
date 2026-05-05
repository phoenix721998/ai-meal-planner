import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MealPlannerService } from '../../services/meal-planner';
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-meal-planner',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './meal-planner.html',
  styleUrl: './meal-planner.css',
})
export class MealPlannerComponent {
  constructor(
    private service: MealPlannerService,
    private cdr: ChangeDetectorRef,
  ) {}
  days: number = 3;
  budgetPerDay: number = 200;
  dietType: string = 'vegetarian';

  response: any = null;
  error: string = '';
  loading: boolean = false;

  generate() {
    //Validation
    if (this.days < 1 || this.days > 7) {
      this.error = 'Days must be at least 1';
      return;
    }

    if (this.budgetPerDay < 50 || this.days > 2000) {
      this.error = 'Budget must be at least ₹50';
      return;
    }

    if (!this.dietType) {
      this.error = 'Please select a diet type';
      return;
    }

    const request = {
      days: this.days,
      budgetPerDay: this.budgetPerDay,
      dietType: this.dietType,
    };

    // RESET EVERYTHING FIRST
    this.response = null;
    this.error = '';
    this.loading = true;

    this.service.generateMealPlan(request).subscribe({
      next: (res) => {
        console.log('FULL RESPONSE:', res);

        this.loading = false;

        if (res && res.data) {
          this.response = res.data;
        } else {
          this.error = res.error;
        }

        this.cdr.markForCheck();
      },
      error: () => {
        this.loading = false;
        this.error = 'Something went wrong';
        this.cdr.markForCheck();
      },
    });
  }

  reset() {
    this.days = 3;
    this.budgetPerDay = 200;
    this.dietType = 'vegetarian';

    this.response = null;
    this.error = '';
    this.loading = false;
  }
}
