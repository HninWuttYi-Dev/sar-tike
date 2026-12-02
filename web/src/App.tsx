import { useCallback, useEffect, useRef, useState, type FormEvent } from 'react';
import { api } from '@/api/client';
import { AuditStickyBoard } from '@/components/AuditStickyBoard';
import { ComposeLetterForm } from '@/components/ComposeLetterForm';
import {
  LetterFlowDiagram,
  type FlowStage,
  type HandlerStates,
} from '@/components/LetterFlowDiagram';
import { Alert, AlertDescription } from '@/components/ui/alert';
import { Badge } from '@/components/ui/badge';
import { Desk } from '@/components/ui/desk';
import type { AuditLog, LetterSentEventPayload, Person } from '@/types';

const PAGE_SIZE = 5;

const IDLE_HANDLERS: HandlerStates = {
  audit: 'idle',
  delivery: 'idle',
  notify: 'idle',
};

function prefersReducedMotion(): boolean {
  return (
    typeof window !== 'undefined' &&
    window.matchMedia('(prefers-reduced-motion: reduce)').matches
  );
}

const wait = (ms: number) => new Promise<void>((resolve) => window.setTimeout(resolve, ms));

export function App() {
  const [people, setPeople] = useState<Person[]>([]);
  const [peopleLoading, setPeopleLoading] = useState(true);
  const [peopleError, setPeopleError] = useState<string | null>(null);

  const [senderId, setSenderId] = useState('');
  const [receiverId, setReceiverId] = useState('');
  const [title, setTitle] = useState('');
  const [body, setBody] = useState('');
  const [notifyReceiver, setNotifyReceiver] = useState(true);

  const [submitting, setSubmitting] = useState(false);
  const [formError, setFormError] = useState<string | null>(null);
  const [formSuccess, setFormSuccess] = useState<string | null>(null);

  const [mailboxCount, setMailboxCount] = useState(0);
  const [mailboxLoading, setMailboxLoading] = useState(false);
  const [flowStage, setFlowStage] = useState<FlowStage>('idle');
  const [handlerStates, setHandlerStates] = useState<HandlerStates>(IDLE_HANDLERS);
  const [showEnvelopeArrive, setShowEnvelopeArrive] = useState(false);
  const [bumpMailbox, setBumpMailbox] = useState(false);
  const [latestEventPayload, setLatestEventPayload] = useState<LetterSentEventPayload | null>(null);

  const [auditLogs, setAuditLogs] = useState<AuditLog[]>([]);
  const [nextCursor, setNextCursor] = useState<number | null>(null);
  const [hasMoreLogs, setHasMoreLogs] = useState(false);
  const [auditLoading, setAuditLoading] = useState(true);
  const [auditLoadingMore, setAuditLoadingMore] = useState(false);
  const [auditError, setAuditError] = useState<string | null>(null);

  const revealTimersRef = useRef<number[]>([]);

  const clearRevealTimers = useCallback(() => {
    for (const id of revealTimersRef.current) {
      window.clearTimeout(id);
    }
    revealTimersRef.current = [];
  }, []);

  useEffect(() => () => clearRevealTimers(), [clearRevealTimers]);

  const fetchAuditLogsFirstPage = useCallback(async () => {
    setAuditLoading(true);
    setAuditError(null);
    try {
      const res = await api.getAuditLogsPaged(null, PAGE_SIZE);
      if (res.isSuccess && res.data) {
        setAuditLogs(res.data.items);
        setNextCursor(res.data.nextCursor);
        setHasMoreLogs(res.data.hasMore);
      } else {
        setAuditError(res.message || 'မှတ်တမ်းများ ဖတ်မရပါ။');
      }
    } catch {
      setAuditError('API နှင့် ချိတ်ဆက်မရပါ။ SarTike.Api ကို run ထားပါသလား စစ်ဆေးပါ။');
    } finally {
      setAuditLoading(false);
    }
  }, []);

  const handleLoadMoreLogs = useCallback(async () => {
    if (!hasMoreLogs || nextCursor == null || auditLoadingMore) return;
    setAuditLoadingMore(true);
    try {
      const res = await api.getAuditLogsPaged(nextCursor, PAGE_SIZE);
      if (res.isSuccess && res.data) {
        setAuditLogs((prev) => {
          const seen = new Set(prev.map((x) => x.id));
          const appended = res.data!.items.filter((x) => !seen.has(x.id));
          return [...prev, ...appended];
        });
        setNextCursor(res.data.nextCursor);
        setHasMoreLogs(res.data.hasMore);
      }
    } catch {
      setAuditError('နောက်ထပ် မှတ်တမ်းများ ဖတ်မရပါ။');
    } finally {
      setAuditLoadingMore(false);
    }
  }, [hasMoreLogs, nextCursor, auditLoadingMore]);

  const fetchMailboxCount = useCallback(async (personId: string) => {
    if (!personId) {
      setMailboxCount(0);
      return;
    }
    setMailboxLoading(true);
    try {
      const res = await api.getMailbox(personId);
      if (res.isSuccess && res.data) {
        setMailboxCount(res.data.length);
      }
    } catch {
      // Keep previous count if transient error occurs
    } finally {
      setMailboxLoading(false);
    }
  }, []);

  useEffect(() => {
    let active = true;
    (async () => {
      setPeopleLoading(true);
      setPeopleError(null);
      try {
        const res = await api.getPeople();
        if (!active) return;
        if (res.isSuccess && res.data && res.data.length > 0) {
          setPeople(res.data);
          setSenderId(res.data[0].id);
          setReceiverId(res.data[1]?.id ?? res.data[0].id);
        } else {
          setPeopleError(res.message || 'လူစာရင်း မတွေ့ပါ။');
        }
      } catch {
        if (active) {
          setPeopleError('API နှင့် ချိတ်ဆက်မရပါ။');
        }
      } finally {
        if (active) setPeopleLoading(false);
      }
    })();

    void fetchAuditLogsFirstPage();
    return () => {
      active = false;
    };
  }, [fetchAuditLogsFirstPage]);

  useEffect(() => {
    void fetchMailboxCount(receiverId);
  }, [receiverId, fetchMailboxCount]);

  const triggerMailboxBump = useCallback((newCount: number) => {
    setMailboxCount(newCount);
    setBumpMailbox(true);
    const id = window.setTimeout(() => setBumpMailbox(false), 450);
    revealTimersRef.current.push(id);
  }, []);

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    clearRevealTimers();
    setFormError(null);
    setFormSuccess(null);
    setShowEnvelopeArrive(false);
    setBumpMailbox(false);
    setHandlerStates(IDLE_HANDLERS);
    setSubmitting(true);

    const reduced = prefersReducedMotion();
    setFlowStage('sending');

    try {
      const [res] = await Promise.all([
        api.sendLetter({
          senderId,
          receiverId,
          title,
          body,
          notifyReceiver,
        }),
        reduced ? Promise.resolve() : wait(650),
      ]);

      const [logsRes, mailboxRes] = await Promise.all([
        api.getAuditLogsPaged(null, PAGE_SIZE),
        receiverId ? api.getMailbox(receiverId) : Promise.resolve(null),
      ]);

      const pageItems = logsRes.isSuccess && logsRes.data ? logsRes.data.items : [];
      const pageCursor = logsRes.isSuccess && logsRes.data ? logsRes.data.nextCursor : null;
      const pageHasMore = logsRes.isSuccess && logsRes.data ? logsRes.data.hasMore : false;

      const nextMailboxCount =
        mailboxRes && mailboxRes.isSuccess && mailboxRes.data
          ? mailboxRes.data.length
          : mailboxCount;

      if (res.isSuccess && res.data) {
        const createdLetter = res.data;
        setLatestEventPayload(createdLetter.eventPayload ?? null);
        setFormSuccess('စာကို စာတိုက်ကနေ ပို့ပေးလိုက်ပြီ။');
        setTitle('');
        setBody('');
        setNextCursor(pageCursor);
        setHasMoreLogs(pageHasMore);

        const newLetterLogs = pageItems.filter((l) => l.targetId === createdLetter.id);
        const sentRow = newLetterLogs.find((l) => l.action === 'Sent');
        const deliveredRow = newLetterLogs.find((l) => l.action === 'Delivered');
        const notifiedRow = newLetterLogs.find((l) => l.action === 'Notified');
        const baseLogs = pageItems.filter((l) => l.targetId !== createdLetter.id);

        if (reduced) {
          setAuditLogs(pageItems);
          setHandlerStates({
            audit: sentRow ? 'done' : 'idle',
            delivery: deliveredRow ? 'done' : 'idle',
            notify: notifiedRow ? 'done' : 'skipped',
          });
          setFlowStage('delivered');
          triggerMailboxBump(nextMailboxCount);
        } else {
          // Comfortable teaching pace: pause on "စာတိုက် ရောက်ပြီ", then reveal each handler + sticky note ~850ms apart.
          setFlowStage('at_post_office');
          setAuditLogs(baseLogs);

          const t0 = window.setTimeout(() => {
            setFlowStage('processing');
            setHandlerStates({
              audit: sentRow ? 'active' : 'idle',
              delivery: 'idle',
              notify: createdLetter.notifyReceiver ? 'idle' : 'skipped',
            });
            if (sentRow) {
              setAuditLogs([sentRow, ...baseLogs]);
            }
          }, 650);

          const t1 = window.setTimeout(() => {
            setHandlerStates({
              audit: sentRow ? 'done' : 'idle',
              delivery: deliveredRow ? 'active' : 'idle',
              notify: createdLetter.notifyReceiver ? 'idle' : 'skipped',
            });
            if (deliveredRow) {
              setAuditLogs([deliveredRow, ...(sentRow ? [sentRow] : []), ...baseLogs]);
              setShowEnvelopeArrive(true);
            }
          }, 650 + 850);

          const t2 = window.setTimeout(() => {
            setHandlerStates({
              audit: sentRow ? 'done' : 'idle',
              delivery: deliveredRow ? 'done' : 'idle',
              notify: notifiedRow ? 'active' : 'skipped',
            });
            setAuditLogs(pageItems);
            setShowEnvelopeArrive(false);
            setFlowStage('delivered');
            triggerMailboxBump(nextMailboxCount);
          }, 650 + 850 * 2);

          const t3 = window.setTimeout(() => {
            setHandlerStates({
              audit: sentRow ? 'done' : 'idle',
              delivery: deliveredRow ? 'done' : 'idle',
              notify: notifiedRow ? 'done' : 'skipped',
            });
          }, 650 + 850 * 3);

          revealTimersRef.current.push(t0, t1, t2, t3);
        }
      } else {
        setFlowStage('rejected');
        setHandlerStates(IDLE_HANDLERS);
        setFormError(res.message || 'စာပို့တာ မအောင်မြင်ပါ။');
        setAuditLogs(pageItems);
        setNextCursor(pageCursor);
        setHasMoreLogs(pageHasMore);
        setMailboxCount(nextMailboxCount);
      }
    } catch {
      setFlowStage('rejected');
      setHandlerStates(IDLE_HANDLERS);
      setFormError('စာတိုက် API နှင့် ချိတ်ဆက်မရပါ။');
    } finally {
      setSubmitting(false);
    }
  };

  const sender = people.find((p) => p.id === senderId);
  const receiver = people.find((p) => p.id === receiverId);

  return (
    <Desk objects={false} className="min-h-screen">
      <div className="mx-auto max-w-[1440px] px-4 py-6 sm:px-6 lg:px-8">
        <header className="mb-6 flex flex-wrap items-center justify-between gap-3 border-b-2 border-[#3a3128]/30 pb-4">
          <div>
            <h1 className="text-2xl font-bold tracking-tight text-[#2a241e] sm:text-3xl">
              📮 စာတိုက် (SarTike)
            </h1>
            <p className="text-sm text-[#3a3128]">
              MediatR Publish/Subscribe နှင့် Audit Logging စနစ် လက်တွေ့သင်ခန်းစာ
            </p>
          </div>
          <Badge variant="secondary" className="bg-[#f7e38a] text-[#2a2420]">
            .NET 10 · MediatR 12 · SQLite
          </Badge>
        </header>

        {peopleError && (
          <Alert variant="destructive" className="mb-4">
            <AlertDescription>{peopleError}</AlertDescription>
          </Alert>
        )}

        <main className="grid grid-cols-1 items-stretch gap-5 lg:grid-cols-[minmax(260px,315px)_1fr_minmax(280px,345px)]">
          <div className="h-full">
            <ComposeLetterForm
              people={people}
              peopleLoading={peopleLoading}
              senderId={senderId}
              receiverId={receiverId}
              title={title}
              body={body}
              notifyReceiver={notifyReceiver}
              submitting={submitting}
              errorMessage={formError}
              successMessage={formSuccess}
              onSenderChange={setSenderId}
              onReceiverChange={setReceiverId}
              onTitleChange={setTitle}
              onBodyChange={setBody}
              onNotifyChange={setNotifyReceiver}
              onSubmit={handleSubmit}
            />
          </div>

          <div className="h-full">
            <LetterFlowDiagram
              sender={sender}
              receiver={receiver}
              mailboxCount={mailboxCount}
              mailboxLoading={mailboxLoading}
              flowStage={flowStage}
              handlerStates={handlerStates}
              showEnvelopeArrive={showEnvelopeArrive}
              bumpMailbox={bumpMailbox}
              latestEventPayload={latestEventPayload}
            />
          </div>

          <div className="h-full">
            <AuditStickyBoard
              logs={auditLogs}
              loading={auditLoading}
              loadingMore={auditLoadingMore}
              hasMore={hasMoreLogs}
              error={auditError}
              onRefresh={() => void fetchAuditLogsFirstPage()}
              onLoadMore={() => void handleLoadMoreLogs()}
            />
          </div>
        </main>
      </div>
    </Desk>
  );
}

export default App;
