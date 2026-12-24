import { Component, signal } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('control-flow-exercises');

  students = [
    { name: 'Rahul', marks: 85 },
    { name: 'Priya', marks: 72 },
    { name: 'David', marks: 45 },
    { name: 'Sneha', marks: 30 },
    { name: 'Arjun', marks: 95 },
  ];

  products = [
    { id: 101, name: 'Laptop', stock: 10 },
    { id: 102, name: 'Mouse', stock: 0 },
    { id: 103, name: 'Keyboard', stock: 3 },
    { id: 104, name: 'Monitor', stock: 15 },
  ];

  day = 1;

  setDay(value: number) {
    this.day = value;
  }

  cities = ['Hyderabad', 'Mumbai', 'Delhi', 'Pune', 'Chennai'];
  showCities = true;

  deleteCity(index: number) {
    this.cities.splice(index, 1);
  }

  clearAll() {
    this.cities = [];
  }

  toggleCities() {
    this.showCities = !this.showCities;
  }
}
