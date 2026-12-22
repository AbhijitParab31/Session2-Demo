// About this file: the shapes of the JSON the API returns (TicketView and TicketSummary in TicketModels.cs).
export interface Ticket {
  id: string;
  title: string;
  priority: 'Low' | 'Medium' | 'High' | 'Critical';
  status: 'Open' | 'InProgress' | 'Resolved';
  ageHours: number;
  slaHours: number;
  slaBreached: boolean;
  commentCount: number;
}

export interface TicketSummary {
  open: number;
  slaBreached: number;
}
