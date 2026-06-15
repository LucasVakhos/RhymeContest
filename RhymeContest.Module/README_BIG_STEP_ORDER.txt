Recommended finish pipeline

1. Stop accepting entries.
2. Stop accepting votes.
3. Validate full ballots.
4. Apply penalties to poets with incomplete ballots.
5. Recalculate score sums.
6. Reveal contest:
       ContestRevealEngine.RevealContest(...)
7. Reputation Engine receives:
       ContestParticipation
       ContestWin
8. Public UI starts reading archive results from ContestRevealSnapshot.

Important:
    Reveal is one-way.
    Do not rebuild snapshot silently after publication.
    If correction is needed, create explicit admin correction flow later.
