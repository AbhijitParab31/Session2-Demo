// About this file: every call to the API lives here. send() turns a failed answer into an error.
import type { Ticket, TicketSummary } from './types';

async function send<T>(url: string): Promise<T> {
  const response = await fetch(url);
  if (!response.ok) {
    throw new Error(`the API answered ${response.status} for ${url}`);
  }
  return (await response.json()) as T;
}

export const getTickets = () => send<Ticket[]>('/api/tickets');

export const getSummary = () => send<TicketSummary>('/api/tickets/summary');
