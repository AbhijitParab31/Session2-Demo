// About this file: the table of tickets. The API decides slaBreached; this only shows it.
// A resolved ticket says Closed in the SLA column.
import type { Ticket } from '../types';

const statusText: Record<Ticket['status'], string> = { Open: 'Open', InProgress: 'In progress', Resolved: 'Resolved' };

export function TicketTable({ tickets }: { tickets: Ticket[] }) {
  if (tickets.length === 0) {
    return <p>No tickets.</p>;
  }

  return (
    <table>
      <thead>
        <tr>
          <th scope="col">Ticket</th>
          <th scope="col">Priority</th>
          <th scope="col">Status</th>
          <th scope="col">Age</th>
          <th scope="col">SLA</th>
          <th scope="col">Comments</th>
        </tr>
      </thead>
      <tbody>
        {tickets.map((ticket) => (
          <tr key={ticket.id}>
            <td>
              <b>{ticket.id}</b> {ticket.title}
            </td>
            <td>{ticket.priority}</td>
            <td>{statusText[ticket.status]}</td>
            <td>{ticket.ageHours} h</td>
            <td>
              {ticket.status === 'Resolved' ? (
                <span className="label done">Closed</span>
              ) : ticket.slaBreached ? (
                <span className="label bad">Breached</span>
              ) : (
                <span className="label ok">Within {ticket.slaHours} h</span>
              )}
            </td>
            <td>{ticket.commentCount}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
