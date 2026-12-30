import { Injectable } from '@angular/core';
import { Task, CreateTaskRequest } from '../models/task';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

interface PagedResponse<T> {
  items: T[];
  totalTasks: number;
  totalPages: number;
  pageSize: number;
  currentPage: number;
}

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
  private apiUrl = 'https://localhost:7216/api/Tasks';

    nextTaskId = 4;

//     getTasks(): Task[] {
//   return this.tasks;
// }
  getTasks(): Observable<PagedResponse<Task>> {
    return this.http.get<PagedResponse<Task>>(this.apiUrl);
  }

    addTask(title: string): void {
    const newTask = {
        id: this.nextTaskId,
        title: title
    };

  this.tasks.push(newTask);
  this.nextTaskId++;
    }

createTask(task: CreateTaskRequest): Observable<Task> {
  return this.http.post<Task>(this.apiUrl, task);
}   

    deleteTask(id: number): void {
    this.tasks = this.tasks.filter(task => task.id !== id);
    }
 deleteTaskFromApi(id: number): Observable<void> {
  return this.http.delete<void>(`${this.apiUrl}/${id}`);
}

    updateTask(id: number, newTitle: string): void {
         const task = this.tasks.find(task => task.id === id);
        if(task) {
    task.title = newTitle;
  }
    }
}
