import { FormsModule } from '@angular/forms';
import { Task } from '../../models/task';
import { TaskService } from '../../services/task';
import { Component, ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-tasks',
  imports: [FormsModule],
  templateUrl: './tasks.html',
  styleUrl: './tasks.css',
})
export class Tasks {
  tasks: Task[] = [];

  newTask = '';
  editingTaskId: number | null = null;
  editedTitle = '';

constructor(
  private taskService: TaskService,
  private cdr: ChangeDetectorRef
) {
  this.loadTasks();
}


  loadTasks(): void {
    this.taskService.getTasks().subscribe({
      next: (response) => {
        this.tasks = response.items;
        this.cdr.markForCheck();
        console.log('Tasks loaded:', this.tasks);
      },
      error: (error) => {
        console.error('Error loading tasks:', error);
      }
    });
  }

 addTask(): void {
  const newTask = {
    title: this.newTask,
    status: 'Open' as const,
    priority: 'Medium' as const,
    projectId: 2
  };

  this.taskService.createTask(newTask).subscribe({
    next: () => {
      this.newTask = '';
      this.loadTasks();
    },
    error: (error) => {
      console.error('Error creating task:', error);
    }
  });
}
  


 deleteTask(id: number): void {
  this.taskService.deleteTaskFromApi(id).subscribe({
    next: () => {
      this.loadTasks();
    },
    error: (error) => {
      console.error('Error deleting task:', error);
    }
  });
}

  editTask(id: number): void {
    const task = this.tasks.find(task => task.id === id);

    if (task) {
      this.editedTitle = task.title;
    }

    this.editingTaskId = id;
  }

  updateTask(): void {
    if (this.editingTaskId !== null) {
      this.taskService.updateTask(this.editingTaskId, this.editedTitle);
    }

    this.editingTaskId = null;
    this.editedTitle = '';
  }
}