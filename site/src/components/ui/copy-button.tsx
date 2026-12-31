import * as React from "react";
import { Check, Copy } from "lucide-react";

import { Button } from "@/components/ui/button";
import { Tooltip, TooltipContent, TooltipTrigger } from "@/components/ui/tooltip";
import { cn } from "@/lib/utils";

type CopyState = "idle" | "copied" | "failed";

/** Copies `value` to the clipboard. The result is announced to screen readers through a polite live region. */
function CopyButton({ value, label, className }: { value: string; label: string; className?: string }) {
  const [feedback, setFeedback] = React.useState<{ value: string; state: CopyState }>({ value, state: "idle" });
  const generation = React.useRef(0);
  const timer = React.useRef<number | undefined>(undefined);

  // Reset feedback during render so a changed value never displays the previous result.
  if (feedback.value !== value) {
    setFeedback({ value, state: "idle" });
  }

  React.useLayoutEffect(() => () => {
    generation.current += 1;
    window.clearTimeout(timer.current);
    timer.current = undefined;
  }, [value]);

  async function copy() {
    const request = ++generation.current;
    window.clearTimeout(timer.current);
    timer.current = undefined;
    setFeedback({ value, state: "idle" });

    let ok: boolean;
    try {
      await navigator.clipboard.writeText(value);
      ok = true;
    } catch {
      ok = false;
    }
    if (request !== generation.current) return;

    setFeedback({ value, state: ok ? "copied" : "failed" });
    timer.current = window.setTimeout(() => {
      if (request !== generation.current) return;
      timer.current = undefined;
      setFeedback({ value, state: "idle" });
    }, 2000);
  }

  const state = feedback.value === value ? feedback.state : "idle";

  const tip = state === "copied" ? "Copied" : state === "failed" ? "Copy failed: select the text instead" : label;
  return (
    <>
      <Tooltip>
        <TooltipTrigger asChild>
          <Button type="button" variant="secondary" size="icon" className={cn("size-11", className)} onClick={copy} aria-label={label}>
            {state === "copied" ? <Check aria-hidden="true" className="text-success" /> : <Copy aria-hidden="true" />}
          </Button>
        </TooltipTrigger>
        <TooltipContent>{tip}</TooltipContent>
      </Tooltip>
      <span className="sr-only" role="status" aria-live="polite">
        {state === "copied" ? "Copied to the clipboard." : state === "failed" ? "Could not copy. Select the text and copy it instead." : ""}
      </span>
    </>
  );
}

export { CopyButton };
