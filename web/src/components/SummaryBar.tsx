// About this file: the two boxes at the top: open tickets and SLA breaches.
import type { TicketSummary } from '../types';

export function SummaryBar({ summary }: { summary: TicketSummary }) {
  return (
    <section aria-label="Summary" className="summary">
      <div>
        <span>Open</span>
        <strong>{summary.open}</strong>
      </div>
      <div className="bad">
        <span>SLA breached</span>
        <strong>{summary.slaBreached}</strong>
      </div>
    </section>
  );
}
