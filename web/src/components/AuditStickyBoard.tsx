import { AlertCircle, ChevronDown, RefreshCw } from 'lucide-react';
import { Alert, AlertDescription } from '@/components/ui/alert';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import {
  Card,
  CardAction,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from '@/components/ui/card';
import { Paper } from '@/components/ui/paper';
import { Tape } from '@/components/ui/tape';
import type { AuditLog } from '@/types';

interface AuditStickyBoardProps {
  logs: AuditLog[];
  loading: boolean;
  loadingMore: boolean;
  hasMore: boolean;
  error: string | null;
  onRefresh: () => void;
  onLoadMore: () => void;
}

const ACTION_LABELS: Record<string, string> = {
  Sent: 'ပို့စာမှတ်တမ်း',
  Delivered: 'ပို့ဆောင်ပြီး',
  Notified: 'အကြောင်းကြား',
  Rejected: 'ပယ်ချခံရ',
};

function formatLocalTime(iso: string): string {
  const date = new Date(iso);
  if (Number.isNaN(date.getTime())) {
    return '--:--';
  }
  return date.toLocaleTimeString('en-GB', {
    hour: '2-digit',
    minute: '2-digit',
    hour12: false,
  });
}

export function AuditStickyBoard({
  logs,
  loading,
  loadingMore,
  hasMore,
  error,
  onRefresh,
  onLoadMore,
}: AuditStickyBoardProps) {
  return (
    <Card stock="ledger" edge="torn" tilt={false} className="h-full gap-4 py-5">
      <CardHeader className="border-b pb-3">
        <CardTitle className="text-xl">စာတိုက်က လုပ်ပေးတာ</CardTitle>
        <CardDescription className="text-[#4a423b]">Audit History Book</CardDescription>
        <CardAction>
          <Button
            type="button"
            variant="outline"
            size="sm"
            onClick={onRefresh}
            disabled={loading}
            title="ပြန်စစ်မယ်"
          >
            <RefreshCw className={`h-3.5 w-3.5 ${loading ? 'animate-spin' : ''}`} />
            <span>ပြန်စစ်</span>
          </Button>
        </CardAction>
      </CardHeader>

      <CardContent className="flex flex-1 flex-col gap-4">
        {error && (
          <Alert variant="destructive">
            <AlertCircle className="h-4 w-4" />
            <AlertDescription>{error}</AlertDescription>
          </Alert>
        )}

        {loading && logs.length === 0 ? (
          <div className="py-10 text-center text-sm text-[#4a423b]">
            မှတ်တမ်းများ ဖတ်နေတယ်...
          </div>
        ) : logs.length === 0 ? (
          <Paper stock="slip" tilt={false} className="p-6 text-center text-sm text-[#4a423b]">
            စာတိုက် မှတ်တမ်း မရှိသေးဘူး။ ဘယ်ဘက်ကနေ စာတစ်စောင် ပို့ကြည့်ပါ။
          </Paper>
        ) : (
          <>
            <ol
              aria-label="Audit history entries, newest first"
              className="flex max-h-[560px] flex-col gap-5 overflow-y-auto px-2 pb-2 pt-3"
            >
              {logs.map((log, idx) => {
                const isRejected = log.action === 'Rejected';
                const label = ACTION_LABELS[log.action] ?? log.action;
                const tiltAngle = isRejected ? -1.4 : idx % 2 === 0 ? -0.7 : 0.7;

                return (
                  <li key={log.id} className="list-none">
                    <Paper
                      as="article"
                      stock={isRejected ? 'sticky-pink' : 'sticky-yellow'}
                      tape={isRejected ? false : 'top'}
                      tilt={tiltAngle}
                      seed={log.id}
                      className="p-4 pt-5"
                    >
                      {isRejected && (
                        <Tape
                          color="tomato"
                          seed={`${log.id}-red-tape`}
                          className="absolute -top-3 left-1/2 -ml-9"
                        />
                      )}
                      <div className="flex items-center justify-between gap-2">
                        <Badge variant={isRejected ? 'destructive' : 'outline'}>
                          {label}
                        </Badge>
                        <time
                          dateTime={log.actionDateTime}
                          className="font-mono text-xs font-semibold text-[#4a423b]"
                        >
                          {formatLocalTime(log.actionDateTime)}
                        </time>
                      </div>

                      <p className="mt-2.5 text-sm leading-relaxed">
                        {log.message}
                      </p>

                      {log.changes && (
                        <p className="mt-2 rounded bg-white/55 px-2 py-0.5 font-mono text-[11px] text-[#4a423b]">
                          {log.changes}
                        </p>
                      )}
                    </Paper>
                  </li>
                );
              })}
            </ol>

            {hasMore && (
              <Button
                type="button"
                variant="outline"
                size="sm"
                onClick={onLoadMore}
                disabled={loadingMore}
                className="mt-auto w-full"
              >
                <ChevronDown className="h-4 w-4" />
                <span>{loadingMore ? 'ထပ်ဖတ်နေတယ်...' : 'နောက်ထပ် ကြည့်မယ် (Load more)'}</span>
              </Button>
            )}
          </>
        )}
      </CardContent>
    </Card>
  );
}
