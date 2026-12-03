using System;
using System.Collections.Generic;

namespace CyberDefense.Tutorial
{
    // Modular, event-driven instruction queue that advances only on real player actions.
    public sealed class TutorialEngine
    {
        private readonly List<TutorialStepDefinition> queue = new List<TutorialStepDefinition>();
        private readonly Dictionary<string, int> idToIndex = new Dictionary<string, int>(StringComparer.Ordinal);
        private int currentIndex = -1;

        public TutorialContext Context { get; } = new TutorialContext();
        public bool IsRunning { get; private set; }
        public bool IsWaitingForStartCondition { get; private set; }
        public bool IsWaitingForContext { get; private set; }
        public int CurrentIndex => currentIndex;
        public int StepCount => queue.Count;
        public TutorialStepDefinition PendingStep =>
            IsRunning && currentIndex >= 0 && currentIndex < queue.Count ? queue[currentIndex] : null;
        public TutorialStepDefinition CurrentStep =>
            IsRunning && currentIndex >= 0 && currentIndex < queue.Count ? queue[currentIndex] : null;

        public event Action<TutorialStepDefinition> OnStepStarted;
        public event Action<TutorialStepDefinition> OnStepCompleted;
        public event Action<TutorialStepDefinition> OnRepeatRequested;
        public event Action OnQueueCompleted;

        public void BeginQueue(IEnumerable<TutorialStepDefinition> steps, RoleType role)
        {
            queue.Clear();
            idToIndex.Clear();
            currentIndex = -1;
            IsRunning = false;
            IsWaitingForStartCondition = false;
            Context.LocalRole = role;
            Context.ResetStepTracking();

            if (steps != null)
            {
                foreach (var step in steps)
                {
                    if (step == null || string.IsNullOrEmpty(step.Id)) continue;
                    if (!step.MatchesRole(role)) continue;
                    if (idToIndex.ContainsKey(step.Id)) continue; // Avoid duplicate instructions
                    idToIndex[step.Id] = queue.Count;
                    queue.Add(step);
                }
            }

            if (queue.Count == 0)
            {
                OnQueueCompleted?.Invoke();
                return;
            }

            IsRunning = true;
            EnterStep(0);
        }

        public void Tick()
        {
            if (!IsRunning) return;
            var step = CurrentStep;
            if (step == null) { FinishQueue(); return; }

            if (IsWaitingForStartCondition)
            {
                if (step.SkipCondition != null && step.SkipCondition(Context))
                {
                    AdvancePastSkippedStep();
                    return;
                }
                bool startReady = step.StartCondition == null || step.StartCondition(Context);
                if (!startReady)
                {
                    IsWaitingForContext = false;
                    return;
                }
                if (!step.HasVisualContext(Context))
                {
                    IsWaitingForContext = true;
                    return;
                }

                IsWaitingForStartCondition = false;
                IsWaitingForContext = false;
                Context.ResetStepTracking();
                OnStepStarted?.Invoke(step);
                return;
            }

            if (!string.IsNullOrEmpty(step.RevertToStepId) && step.RevertCondition != null && step.RevertCondition(Context))
            {
                if (idToIndex.TryGetValue(step.RevertToStepId, out int revertIndex))
                {
                    EnterStep(revertIndex);
                    return;
                }
            }

            if (step.CompletionCondition != null && step.CompletionCondition(Context))
            {
                CompleteCurrentStep();
            }
            else if (step.AutoAdvanceOnAudioEnd && Context.StepAudioFinished && step.HasVisualContext(Context))
            {
                CompleteCurrentStep();
            }
            else if (step.AllowManualContinue && Context.ManualContinuePressed)
            {
                CompleteCurrentStep();
            }
        }

        public void CompleteCurrentStep()
        {
            var step = CurrentStep;
            if (step == null) return;

            OnStepCompleted?.Invoke(step);
            string nextId = step.NextStepId;
            if (!string.IsNullOrEmpty(nextId) && idToIndex.TryGetValue(nextId, out int explicitIndex))
            {
                EnterStep(explicitIndex);
                return;
            }

            int nextIndex = currentIndex + 1;
            if (nextIndex < queue.Count) EnterStep(nextIndex);
            else FinishQueue();
        }

        public void RepeatCurrentInstruction()
        {
            var step = CurrentStep;
            if (step != null && !IsWaitingForStartCondition)
                OnRepeatRequested?.Invoke(step);
        }

        public void Stop()
        {
            IsRunning = false;
            IsWaitingForStartCondition = false;
            IsWaitingForContext = false;
            currentIndex = -1;
            Context.ResetStepTracking();
        }

        public bool IsActionAllowed(string actionTag)
        {
            if (string.Equals(actionTag, "escape", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(actionTag, "pause", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(actionTag, "settings", StringComparison.OrdinalIgnoreCase))
                return true;

            var step = CurrentStep;
            if (!IsRunning || step == null || IsWaitingForStartCondition || !step.BlockIrrelevantActions)
                return true;

            if (string.IsNullOrEmpty(step.AllowedActionTag) || step.AllowedActionTag == "any")
                return true;

            return string.Equals(step.AllowedActionTag, actionTag, StringComparison.OrdinalIgnoreCase);
        }

        private void EnterStep(int index)
        {
            while (index >= 0 && index < queue.Count)
            {
                currentIndex = index;
                Context.ResetStepTracking();
                var step = queue[currentIndex];
                if (step.SkipCondition != null && step.SkipCondition(Context))
                {
                    index++;
                    continue;
                }
                if (step.StartCondition != null && !step.StartCondition(Context))
                {
                    IsWaitingForStartCondition = true;
                    IsWaitingForContext = false;
                    return;
                }
                if (!step.HasVisualContext(Context))
                {
                    IsWaitingForStartCondition = true;
                    IsWaitingForContext = true;
                    return;
                }

                IsWaitingForStartCondition = false;
                IsWaitingForContext = false;
                OnStepStarted?.Invoke(step);
                return;
            }

            FinishQueue();
        }

        private void AdvancePastSkippedStep()
        {
            int nextIndex = currentIndex + 1;
            if (nextIndex < queue.Count) EnterStep(nextIndex);
            else FinishQueue();
        }

        private void FinishQueue()
        {
            IsRunning = false;
            IsWaitingForStartCondition = false;
            IsWaitingForContext = false;
            currentIndex = -1;
            Context.ResetStepTracking();
            OnQueueCompleted?.Invoke();
        }
    }
}
