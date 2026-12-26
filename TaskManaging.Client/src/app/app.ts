import { Component} from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { TaskService } from './services/task';
import { Task } from './models/task';

@Component({
  imports: [RouterOutlet, FormsModule], 
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  tasks: Task[] = [];
constructor(private taskService: TaskService) {
  this.tasks = this.taskService.getTasks();
}
  title = 'TaskManaging';
  newTask = '';
  editingTaskId: number | null = null;
  editedTitle = '';


  addTask() {
    this.taskService.addTask(this.newTask);
    this.newTask = '';
  }
  deleteTask(id: number) {
  this.taskService.deleteTask(id);
  this.tasks = this.taskService.getTasks();
}
  editTask(id: number) {
  const task = this.tasks.find(task => task.id == id);
  if(task) {
    this.editedTitle = task.title;
  }
    this.editingTaskId = id;

}

updateTask() {
  if (this.editingTaskId !== null) {
    this.taskService.updateTask(
      this.editingTaskId,
      this.editedTitle
    );
  }

  this.editingTaskId = null;
  this.editedTitle = '';
}
}
