// About this file: the page. It loads the summary once and the tickets each time the priority changes,
// and shows an error with a "Try again" button if the API can't be reached.
import { useCallback, useEffect, useState } from 'react';
import { getSummary, getTickets } from './api';
import { PriorityFilter } from './components/PriorityFilter';
import { SummaryBar } from './components/SummaryBar';
import { TicketTable } from './components/TicketTable';
import type { Ticket, TicketSummary } from './types';

export function App() {
  const [tickets, setTickets] = useState<Ticket[]>([]);
  const [summary, setSummary] = useState<TicketSummary | null>(null);
  const [priority, setPriority] = useState('');
  const [error, setError] = useState<string | null>(null);

  const loadSummary = useCallback(async () => {
    try {
      setSummary(await getSummary());
      setError(null);
    } catch (e) {
      setError(e instanceof Error ? e.message : 'unknown error');
    }
  }, []);

  const loadTickets = useCallback(async () => {
    try {
      setTickets(await getTickets(priority));
      setError(null);
    } catch (e) {
      setError(e instanceof Error ? e.message : 'unknown error');
    }
  }, [priority]);

  useEffect(() => {
    void loadSummary();
  }, [loadSummary]);

  useEffect(() => {
    void loadTickets();
  }, [loadTickets]);

  return (
    <main>
      <h1>Service desk</h1>
      {error && (
        <div role="alert" className="error">
          <p>Can't load the tickets. Is the API running? ({error})</p>
          <button onClick={() => void Promise.all([loadSummary(), loadTickets()])}>Try again</button>
        </div>
      )}
      {!error && !summary && <p>Loading tickets…</p>}
      {!error && summary && (
        <>
          <SummaryBar summary={summary} />
          <PriorityFilter value={priority} onChange={setPriority} />
          <TicketTable tickets={tickets} />
        </>
      )}
    </main>
  );
}
