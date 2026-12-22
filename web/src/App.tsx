// About this file: the page. It loads the tickets and the summary, and shows an error with
// a "Try again" button if the API can't be reached.
import { useCallback, useEffect, useState } from 'react';
import { getSummary, getTickets } from './api';
import { SummaryBar } from './components/SummaryBar';
import { TicketTable } from './components/TicketTable';
import type { Ticket, TicketSummary } from './types';

export function App() {
  const [tickets, setTickets] = useState<Ticket[]>([]);
  const [summary, setSummary] = useState<TicketSummary | null>(null);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async () => {
    try {
      const [list, numbers] = await Promise.all([getTickets(), getSummary()]);
      setTickets(list);
      setSummary(numbers);
      setError(null);
    } catch (e) {
      setError(e instanceof Error ? e.message : 'unknown error');
    }
  }, []);

  useEffect(() => {
    void load();
  }, [load]);

  return (
    <main>
      <h1>Service desk</h1>
      {error && (
        <div role="alert" className="error">
          <p>Can't load the tickets. Is the API running? ({error})</p>
          <button onClick={() => void load()}>Try again</button>
        </div>
      )}
      {!error && !summary && <p>Loading tickets…</p>}
      {!error && summary && (
        <>
          <SummaryBar summary={summary} />
          <TicketTable tickets={tickets} />
        </>
      )}
    </main>
  );
}
