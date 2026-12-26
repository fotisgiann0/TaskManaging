import { Injectable } from '@angular/core';
import { Task } from '../models/task';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class TaskService {
    constructor(private http: HttpClient) {}
    tasks: Task[] = [
  { id: 1, title: 'Learn Angular' },
  { id: 2, title: 'Build Login Page' },
  { id: 3, title: 'Connect to .NET API' }
];

    nextTaskId = 4;

    getTasks(): Task[] {
  return this.tasks;
}

    addTask(title: string): void {
    const newTask = {
        id: this.nextTaskId,
        title: title
    };

  this.tasks.push(newTask);
  this.nextTaskId++;
    }

    deleteTask(id: number): void {
    this.tasks = this.tasks.filter(task => task.id !== id);
    }

    updateTask(id: number, newTitle: string): void {
         const task = this.tasks.find(task => task.id === id);
        if(task) {
    task.title = newTitle;
  }
    }
}
