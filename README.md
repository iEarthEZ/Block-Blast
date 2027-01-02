# Qubiqo
<img width="354" height="600" alt="image" src="https://github.com/user-attachments/assets/f321a173-4781-4faa-b5bf-11231672cbc3" />

block game.

## About the Game

Qubiqo is a casual grid-based puzzle game built in Unity. The idea is simple: youre given a board, a selection of differently shaped blocks, and the freedom to place them wherever they fit. Complete an entire row or column to clear it make room for more pieces and keep your game going for as long as possible. NOTE: No ai was used in the development or art.

It takes a few seconds to understand, but getting a good score requires a bit more thought. A placement that looks convenient now might leave you with very few options later. Learning how to manage space recognize patterns and plan ahead is what makes the game interesting.

The project started as a small attempt to recreate the core mechanics of games like Block Blast. Over time it became its own little project with an emphasis on making the gameplay feel fair responsive and satisfying rather than unnecessarily complicated.

Qubiqo is being developed as an independent project, and the current version is an early playable demo. There is still plenty to improve, but the main gameplay foundation is in place.

## How to Play

The objective is to keep placing blocks on the board for as long as possible.

- You receive three randomly generated block pieces at a time.
- Drag a piece onto the board and place it wherever it fits.
- Pieces must fit entirely within the board and cannot overlap existing blocks.
- Completing an entire horizontal row or vertical column clears those blocks.
- Cleared spaces become available again, allowing you to continue playing.
- Once all three pieces have been placed, a new set of three pieces is generated.
- The game ends when none of the remaining pieces can be placed anywhere on the board.

There is no timer or pressure to make quick decisions. Take your time, look at the available pieces, and think about where each placement will leave you.

## The Board and Pieces

Qubiqo currently uses an 8 × 8 grid, giving you 64 individual spaces to work with.

The game includes a collection of different block configurations, ranging from simple single-cell pieces to longer lines, squares, rectangles, corners, L-shaped pieces, T-shaped pieces, and other combinations.

Each piece is made up of individual square blocks. The available shapes are selected randomly, so each batch presents a different combination of possibilities.

The board doesn't change size or speed up as you play. The challenge comes from how you manage the available space.

## Scoring

Your score increases as you place blocks and clear completed lines.

Clearing multiple lines at once gives you additional points, and consecutive line-clearing turns contribute to a combo multiplier.

Your highest score is saved locally, so you can try to beat your previous record across multiple sessions.

## A Note on Fair Gameplay

One thing I wanted to avoid when developing Qubiqo was making the game artificially frustrating.

A puzzle should be challenging because of the decisions you make, not because the game secretly decides that you've played long enough.

The piece generation system checks whether a generated set of three pieces can be placed on the current board in at least one possible order. If a combination cannot be completed, another combination is generated.

This doesn't mean every placement is guaranteed to work. You can still make a poor decision, block off important spaces, and eventually run out of valid moves. That's part of the puzzle.

The goal is to make losses feel like the result of the game you played, rather than something predetermined behind the scenes.

## Controls

**Mouse**
- Click and hold a block piece to pick it up.
- Move the mouse to drag the piece.
- Release the mouse to attempt placement.
- Invalid placements return the piece to its original position.

A placement preview helps indicate where the piece will land. It uses a greyish appearance for valid positions and red for invalid positions.

## Current Development Status

Qubiqo is an ongoing project. The current demo focuses on the core puzzle experience, and development is still underway.

The main areas of development include:

- Improving piece placement and interaction.
- Making the three-piece tray feel more consistent.
- Refining line-clearing animations.
- Improving scoring and combo feedback.
- Completing the Game Over and restart experience.
- Adding sound effects and background music.
- Developing a proper main menu and settings interface.
- Improving compatibility and presentation across different screen sizes.

Some visual and gameplay elements may change as development continues.

## Final Thoughts

Qubiqo is a relatively small project, but it's also a great opportunity to experiment with game design, programming, and the little details that make a simple game enjoyable.

I'm developing it piece by piece, learning along the way, and trying to make something that feels good to play.

Thanks for your time reading it, i appreciate all the feedback from everyone!!!
