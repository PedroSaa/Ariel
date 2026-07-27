interface Step {
  label: string;
  description?: string;
}

interface StepperProps {
  steps: Step[];
  currentStep: number;
  className?: string;
}

export default function Stepper({ steps, currentStep, className = '' }: StepperProps) {
  return (
    <nav aria-label="Progreso" className={className}>
      <ol className="flex items-center">
        {steps.map((step, i) => {
          const status = i < currentStep ? 'complete' : i === currentStep ? 'active' : 'pending';

          return (
            <li key={i} className={`flex items-center ${i < steps.length - 1 ? 'flex-1' : ''}`}>
              <div className="flex items-center gap-2">
                {/* Circle */}
                <span
                  className={[
                    'flex h-8 w-8 shrink-0 items-center justify-center rounded-full text-sm font-semibold transition-colors',
                    status === 'complete' ? 'bg-primary-700 text-white' : '',
                    status === 'active' ? 'border-2 border-primary-700 bg-surface text-primary-700' : '',
                    status === 'pending' ? 'border-2 border-border-base bg-surface text-text-base/45' : '',
                  ].join(' ')}
                >
                  {status === 'complete' ? (
                    <svg className="h-4 w-4" fill="none" stroke="currentColor" strokeWidth={3} viewBox="0 0 24 24">
                      <path strokeLinecap="round" strokeLinejoin="round" d="M5 13l4 4L19 7" />
                    </svg>
                  ) : (
                    i + 1
                  )}
                </span>

                {/* Label */}
                <span className="hidden sm:inline text-sm">
                  <span
                    className={[
                      'font-medium',
                      status === 'active' ? 'text-primary-700' : '',
                      status === 'complete' ? 'text-text-base' : '',
                      status === 'pending' ? 'text-text-base/45' : '',
                    ].join(' ')}
                  >
                    {step.label}
                  </span>
                  {step.description && (
                    <span className="ml-1 text-text-base/65">— {step.description}</span>
                  )}
                </span>
              </div>

              {/* Connector */}
              {i < steps.length - 1 && (
                <div
                  className={[
                    'mx-4 h-px flex-1 transition-colors',
                    i < currentStep ? 'bg-primary-700' : 'bg-border-base',
                  ].join(' ')}
                />
              )}
            </li>
          );
        })}
      </ol>
    </nav>
  );
}
