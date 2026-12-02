import { AlertCircle, CheckCircle2, Send } from 'lucide-react';
import type { FormEvent } from 'react';
import { Alert, AlertDescription } from '@/components/ui/alert';
import { Button } from '@/components/ui/button';
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from '@/components/ui/card';
import { Checkbox } from '@/components/ui/checkbox';
import { Input } from '@/components/ui/input';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select';
import { Textarea } from '@/components/ui/textarea';
import type { Person } from '@/types';

interface ComposeLetterFormProps {
  people: Person[];
  peopleLoading: boolean;
  senderId: string;
  receiverId: string;
  title: string;
  body: string;
  notifyReceiver: boolean;
  submitting: boolean;
  errorMessage: string | null;
  successMessage: string | null;
  onSenderChange: (id: string) => void;
  onReceiverChange: (id: string) => void;
  onTitleChange: (value: string) => void;
  onBodyChange: (value: string) => void;
  onNotifyChange: (checked: boolean) => void;
  onSubmit: (e: FormEvent) => void;
}

export function ComposeLetterForm({
  people,
  peopleLoading,
  senderId,
  receiverId,
  title,
  body,
  notifyReceiver,
  submitting,
  errorMessage,
  successMessage,
  onSenderChange,
  onReceiverChange,
  onTitleChange,
  onBodyChange,
  onNotifyChange,
  onSubmit,
}: ComposeLetterFormProps) {
  return (
    <Card stock="card" edge="torn" tilt={false} className="h-full gap-4 py-5">
      <CardHeader className="border-b pb-3">
        <CardTitle className="text-xl">စာရေးမယ်</CardTitle>
        <CardDescription className="text-[#4a423b]">Compose Letter</CardDescription>
      </CardHeader>

      <CardContent>
        <form onSubmit={onSubmit} className="flex flex-col gap-3.5">
          <div className="flex flex-col gap-1.5 text-sm font-semibold">
            <span>စာရေးသူ</span>
            <Select
              value={senderId}
              onValueChange={onSenderChange}
              disabled={peopleLoading || submitting}
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder="-- စာရေးသူ ရွေးပါ --" />
              </SelectTrigger>
              <SelectContent>
                {people.map((person) => (
                  <SelectItem key={person.id} value={person.id}>
                    {person.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

          <div className="flex flex-col gap-1.5 text-sm font-semibold">
            <span>လက်ခံသူ</span>
            <Select
              value={receiverId}
              onValueChange={onReceiverChange}
              disabled={peopleLoading || submitting}
            >
              <SelectTrigger className="w-full">
                <SelectValue placeholder="-- လက်ခံသူ ရွေးပါ --" />
              </SelectTrigger>
              <SelectContent>
                {people.map((person) => (
                  <SelectItem key={person.id} value={person.id}>
                    {person.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

          <label className="flex flex-col gap-1.5 text-sm font-semibold">
            <span>ခေါင်းစဉ်</span>
            <Input
              type="text"
              placeholder="ဥပမာ - မင်္ဂလာနှစ်သစ်ပါ"
              value={title}
              onChange={(e) => onTitleChange(e.target.value)}
              disabled={submitting}
            />
          </label>

          <label className="flex flex-col gap-1.5 text-sm font-semibold">
            <span>စာကိုယ်</span>
            <Textarea
              rows={4}
              placeholder="စာသား ရေးထည့်ပါ..."
              value={body}
              onChange={(e) => onBodyChange(e.target.value)}
              disabled={submitting}
            />
          </label>

          <label className="flex cursor-pointer items-center gap-2.5 py-1 text-sm">
            <Checkbox
              checked={notifyReceiver}
              onCheckedChange={(checked) => onNotifyChange(checked === true)}
              disabled={submitting}
            />
            <span>လက်ခံသူကို အကြောင်းကြားပေးမယ်</span>
          </label>

          {errorMessage && (
            <Alert variant="destructive">
              <AlertCircle className="h-4 w-4" />
              <AlertDescription>{errorMessage}</AlertDescription>
            </Alert>
          )}

          {successMessage && (
            <Alert variant="success">
              <CheckCircle2 className="h-4 w-4" />
              <AlertDescription>{successMessage}</AlertDescription>
            </Alert>
          )}

          <Button
            type="submit"
            className="mt-1 w-full"
            disabled={submitting || peopleLoading}
          >
            <Send className="h-4 w-4" />
            <span>{submitting ? 'စာတိုက်ကို ပို့နေသည်...' : 'စာတိုက်ကို ပေးမယ်'}</span>
          </Button>
        </form>
      </CardContent>
    </Card>
  );
}
