import { ArrowDown, ArrowRight, Code2, Mail, MailCheck, Send, Stamp, X } from 'lucide-react';
import { useState } from 'react';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import {
  Envelope,
  EnvelopeAddress,
  EnvelopeFront,
  EnvelopeLetter,
  EnvelopeSender,
  EnvelopeTrigger,
} from '@/components/ui/envelope';
import {
  Card,
  CardAction,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from '@/components/ui/card';
import { Paper } from '@/components/ui/paper';
import { Stamp as RubberStamp } from '@/components/ui/stamp';
import type { LetterSentEventPayload, Person } from '@/types';

export type FlowStage =
  | 'idle'
  | 'sending'
  | 'at_post_office'
  | 'processing'
  | 'delivered'
  | 'rejected';

export type HandlerState = 'idle' | 'active' | 'done' | 'skipped';

export interface HandlerStates {
  audit: HandlerState;
  delivery: HandlerState;
  notify: HandlerState;
}

interface LetterFlowDiagramProps {
  sender?: Person;
  receiver?: Person;
  mailboxCount: number;
  mailboxLoading: boolean;
  flowStage: FlowStage;
  handlerStates: HandlerStates;
  showEnvelopeArrive: boolean;
  bumpMailbox: boolean;
  latestEventPayload: LetterSentEventPayload | null;
}

const STATUS_CHIPS: { key: FlowStage; label: string }[] = [
  { key: 'idle', label: 'စာရေးပြီး' },
  { key: 'sending', label: 'စာတိုက်ကို ပို့နေတယ်' },
  { key: 'at_post_office', label: 'စာတိုက် ရောက်ပြီ' },
  { key: 'processing', label: 'စာတိုက်က လုပ်ပေးနေတယ်' },
  { key: 'delivered', label: 'လက်ခံသူ လက်ထဲ ရောက်ပြီ' },
];

function HandlerChip({
  name,
  state,
}: {
  name: string;
  state: HandlerState;
}) {
  const statusText =
    state === 'active'
      ? 'running'
      : state === 'done'
        ? 'done'
        : state === 'skipped'
          ? 'skipped'
          : 'ready';

  return (
    <span
      aria-label={`${name} handler: ${statusText}`}
      className={`inline-flex items-center gap-1 rounded-full border px-2 py-0.5 text-[11px] font-semibold transition-all duration-200 ${
        state === 'active'
          ? 'border-[#2a2420] bg-[#f8dc4c] text-[#2a2420] shadow-[2px_2px_0_#2a2420] scale-105'
          : state === 'done'
            ? 'border-[#2f6b45] bg-[#cfe6a8] text-[#1b4332]'
            : state === 'skipped'
              ? 'border-dashed border-[#6b6660] bg-[#ece6da]/60 text-[#5a554e] opacity-75'
              : 'border-[#2a2420]/40 bg-white/85 text-[#2a2420]'
      }`}
    >
      <span>{name}</span>
      {state === 'skipped' && <span className="text-[10px] italic">(skipped)</span>}
    </span>
  );
}

export function LetterFlowDiagram({
  sender,
  receiver,
  mailboxCount,
  mailboxLoading,
  flowStage,
  handlerStates,
  showEnvelopeArrive,
  bumpMailbox,
  latestEventPayload,
}: LetterFlowDiagramProps) {
  const [payloadOpen, setPayloadOpen] = useState(false);
  const activeIndex = STATUS_CHIPS.findIndex((c) => c.key === flowStage);

  return (
    <Card stock="dot-grid" edge="torn" tilt={false} className="relative h-full justify-between gap-3 py-5">
      <CardHeader className="border-b pb-3">
        <CardTitle className="text-xl">စာတိုက် လုပ်ဆောင်ပုံ (Pub/Sub)</CardTitle>
        <CardDescription className="text-[#4a423b]">
          MediatR Publish / Subscribe
        </CardDescription>
        <CardAction>
          <Button
            type="button"
            variant="outline"
            size="xs"
            onClick={() => setPayloadOpen((v) => !v)}
            className="text-xs"
          >
            <Code2 className="h-3.5 w-3.5" />
            <span>Event payload</span>
            <span className="text-[10px] text-[#4a423b]">(Show event)</span>
          </Button>
        </CardAction>
      </CardHeader>

      <CardContent className="flex flex-col gap-3.5">
        {/* Step chips */}
        <div className="flex flex-wrap items-center justify-center gap-1.5 text-xs font-semibold">
          <Badge variant="secondary">တိုက်ရိုက် မပို့ဘူး</Badge>
          <span aria-hidden="true">→</span>
          <Badge variant="secondary">စာတိုက်ကို အပ်မယ်</Badge>
          <span aria-hidden="true">→</span>
          <Badge variant="secondary">စာတိုက်က ပို့ပေးမယ်</Badge>
        </div>

        {/* Three-card flow: vertical stack below 900px, 1fr -> 1.25fr -> 1fr equal-height above 900px */}
        <div className="flow-cards-grid py-1">
          {/* Sender card */}
          <Paper
            stock="card"
            edge="torn"
            tilt={false}
            className="flex h-full min-h-[168px] flex-col items-center justify-start gap-2 p-3.5 pt-4 text-center"
          >
            <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full border border-[#2a2420]/30 bg-[#ece6da]">
              <Send className="h-4 w-4" />
            </div>
            <div className="flex flex-col items-center leading-tight">
              <span className="text-xs font-bold text-[#2a2420]">စာရေးသူ</span>
              <span className="text-[10px] font-medium uppercase tracking-wider text-[#4a423b]">Sender</span>
            </div>
            <p className="mt-1 text-base font-bold leading-snug">
              {sender ? sender.name : '—'}
            </p>
          </Paper>

          {/* Connector arrow */}
          <div className="flex items-center justify-center text-[#4a423b]" aria-hidden="true">
            <ArrowDown className="h-4 w-4 min-[900px]:hidden" />
            <ArrowRight className="hidden h-4 w-4 min-[900px]:block" />
          </div>

          {/* Post Office pinned card */}
          <Paper
            stock="card"
            edge="torn"
            fastener="pin"
            fastenerTone="tomato"
            tilt={false}
            className="flex h-full min-h-[168px] flex-col items-center justify-start gap-2 p-3.5 pt-4 text-center"
          >
            <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full border border-[#2a2420]/30 bg-[#f7e38a]">
              <Stamp className="h-4 w-4" />
            </div>
            <div className="flex flex-col items-center leading-tight">
              <span className="text-xs font-bold text-[#8c3d19]">စာတိုက်</span>
              <span className="text-[10px] font-medium uppercase tracking-wider text-[#4a423b]">MediatR</span>
            </div>

            {flowStage === 'delivered' && (
              <RubberStamp text="DELIVERED" ink="green" size={82} tilt={-4} />
            )}
            {flowStage === 'rejected' && (
              <RubberStamp text="REJECTED" ink="red" size={80} tilt={4} />
            )}

            <div className="mt-auto flex flex-wrap justify-center gap-1 pt-1">
              <HandlerChip name="Audit" state={handlerStates.audit} />
              <HandlerChip name="Delivery" state={handlerStates.delivery} />
              <HandlerChip name="Notify" state={handlerStates.notify} />
            </div>
          </Paper>

          {/* Connector arrow */}
          <div className="flex items-center justify-center text-[#4a423b]" aria-hidden="true">
            <ArrowDown className="h-4 w-4 min-[900px]:hidden" />
            <ArrowRight className="hidden h-4 w-4 min-[900px]:block" />
          </div>

          {/* Receiver card */}
          <Paper
            stock="card"
            edge="torn"
            tilt={false}
            className="flex h-full min-h-[168px] flex-col items-center justify-start gap-2 p-3.5 pt-4 text-center"
          >
            <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full border border-[#2a2420]/30 bg-[#cfe6a8]">
              <MailCheck className="h-4 w-4 text-[#2f6b45]" />
            </div>
            <div className="flex flex-col items-center leading-tight">
              <span className="text-xs font-bold text-[#2a2420]">လက်ခံသူ</span>
              <span className="text-[10px] font-medium uppercase tracking-wider text-[#4a423b]">Receiver</span>
            </div>
            <p className="mt-1 text-base font-bold leading-snug">
              {receiver ? receiver.name : '—'}
            </p>

            {/* Mailbox badge with dedicated non-overlapping envelope arrival slot */}
            <div className="relative flex items-center justify-center">
              {showEnvelopeArrive && (
                <span
                  aria-hidden="true"
                  className="animate-envelope-arrive pointer-events-none absolute -left-2 z-20 inline-flex items-center justify-center rounded-full border border-[#2a2420] bg-[#f7e38a] p-1 shadow-sm"
                >
                  <Mail className="h-3.5 w-3.5 text-[#2c4f9e]" />
                </span>
              )}
              <Badge
                variant="secondary"
                className={bumpMailbox ? 'animate-mailbox-bump' : undefined}
              >
                {mailboxLoading ? 'စစ်နေသည်...' : `စာ ${mailboxCount} စောင်`}
              </Badge>
            </div>
          </Paper>
        </div>

        <p className="break-words text-center font-mono text-[11px] leading-tight text-[#4a423b]">
          Publish(LetterSentEvent)
        </p>

        {/* Interactive Looseleaf Envelope (hover or click to peek at the letter) */}
        <div className="flex flex-col items-center pt-1">
          <Envelope
            openOnHover
            stock="kraft"
            stamp="tomato"
            open={flowStage === 'delivered' ? true : undefined}
            className="max-w-[300px]"
          >
            <EnvelopeLetter stock="index-card" className="p-3 text-left">
              <p className="text-xs font-bold text-[#2a241e]">
                {latestEventPayload ? latestEventPayload.title : 'စာတိုက် စာအိတ်'}
              </p>
              <p className="mt-0.5 text-[11px] text-[#4a423b]">
                {latestEventPayload
                  ? `${sender?.name ?? ''} → ${receiver?.name ?? ''}`
                  : 'Hover or press the envelope to peek'}
              </p>
            </EnvelopeLetter>
            <EnvelopeFront>
              <EnvelopeSender>
                ပို့သူ: {sender ? sender.name : '—'}
              </EnvelopeSender>
              <EnvelopeAddress className="text-base">
                {receiver ? receiver.name : '—'}
              </EnvelopeAddress>
            </EnvelopeFront>
            <EnvelopeTrigger>စာအိတ် ဖွင့်ကြည့်မယ်</EnvelopeTrigger>
          </Envelope>
        </div>

        {/* Event payload popover/modal */}
        {payloadOpen && (
          <div
            role="dialog"
            aria-label="Published LetterSentEvent payload"
            className="rounded-lg border-2 border-[#2a2420] bg-[#fbf8f1] p-3 text-left shadow-[3px_3px_0_#2a2420]"
          >
            <div className="mb-2 flex items-center justify-between gap-2 border-b border-dashed border-[#2a2420]/30 pb-1.5">
              <span className="font-mono text-xs font-bold text-[#2a2420]">
                LetterSentEvent (INotification)
              </span>
              <button
                type="button"
                onClick={() => setPayloadOpen(false)}
                aria-label="Close event payload"
                className="rounded p-0.5 text-[#4a423b] hover:bg-[#ece6da]"
              >
                <X className="h-4 w-4" />
              </button>
            </div>
            {latestEventPayload ? (
              <pre className="max-h-48 overflow-auto font-mono text-[11px] leading-relaxed text-[#2a2420]">
                {JSON.stringify(latestEventPayload, null, 2)}
              </pre>
            ) : (
              <p className="text-xs text-[#4a423b]">
                စာတစ်စောင် ပို့ပြီးမှ နောက်ဆုံး Publish လုပ်ထားတဲ့ Event JSON ကို ကြည့်နိုင်ပါမယ်။
              </p>
            )}
          </div>
        )}
      </CardContent>

      {/* Bottom status chips */}
      <CardFooter className="border-t pt-4">
        <div className="flex w-full flex-wrap items-center justify-center gap-1.5 text-xs">
          {STATUS_CHIPS.map((chip, index) => {
            const isActive = flowStage !== 'rejected' && index === activeIndex;
            const isPassed = flowStage !== 'rejected' && activeIndex > index;
            return (
              <Badge
                key={chip.key}
                variant={isActive ? 'default' : isPassed ? 'secondary' : 'outline'}
                className={isPassed ? 'bg-[#cfe6a8] text-[#2a2420]' : undefined}
              >
                {chip.label}
              </Badge>
            );
          })}
        </div>
      </CardFooter>
    </Card>
  );
}
