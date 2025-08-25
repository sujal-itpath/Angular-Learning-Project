export interface Task {
  id: number;
  taskName: string;
  description: string;
  startDate: string;
  endDate: string;
  statusId: number;
  userId: number;
  createdByAdmin: boolean;
}