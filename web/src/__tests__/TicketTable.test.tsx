// About this file: tests for the table, in the team's style: find by role or text, one behaviour each.
import { render, screen, within } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { TicketTable } from '../components/TicketTable';
import { tickets } from './fixtures';

describe('TicketTable', () => {
  it('shows one row per ticket', () => {
    render(<TicketTable tickets={tickets} />);
    const body = screen.getAllByRole('rowgroup')[1];
    expect(within(body).getAllByRole('row')).toHaveLength(3);
  });

  it('shows Breached or the SLA hours for each ticket', () => {
    render(<TicketTable tickets={tickets} />);
    expect(screen.getByText('VPN drops every hour').closest('tr')).toHaveTextContent('Breached');
    expect(screen.getByText('Payments API returns 500 errors').closest('tr')).toHaveTextContent('Within 4 h');
  });

  it('says so when there are no tickets', () => {
    render(<TicketTable tickets={[]} />);
    expect(screen.getByText('No tickets.')).toBeInTheDocument();
  });

  it('shows Closed for a resolved ticket', () => {
    const resolved = { ...tickets[0], id: 'T-105', title: 'Build server disk is full', status: 'Resolved' as const };
    render(<TicketTable tickets={[resolved]} />);
    expect(screen.getByText('Build server disk is full').closest('tr')).toHaveTextContent('Closed');
  });
});
