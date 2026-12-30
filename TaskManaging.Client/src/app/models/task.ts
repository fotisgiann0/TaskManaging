export interface Task {
  id: number;
  title: string;
}
export interface CreateTaskRequest {
  title: string;
  description?: string;
  status: 'Open' | 'InProgress' | 'Closed';
  priority: 'Low' | 'Medium' | 'High';
  dueDate?: string | null;
  projectId: number;
}