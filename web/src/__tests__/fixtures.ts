// About this file: sample tickets for the tests.
import type { Ticket } from '../types';

export const tickets: Ticket[] = [
  { id: 'T-104', title: 'Payments API returns 500 errors', priority: 'Critical', status: 'Open', ageHours: 3, slaHours: 4, slaBreached: false, commentCount: 0 },
  { id: 'T-101', title: 'VPN drops every hour', priority: 'High', status: 'Open', ageHours: 10, slaHours: 8, slaBreached: true, commentCount: 2 },
  { id: 'T-102', title: 'Password reset for a new joiner', priority: 'Medium', status: 'InProgress', ageHours: 5, slaHours: 24, slaBreached: false, commentCount: 0 },
];
