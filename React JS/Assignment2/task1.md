# Task 2: Tic Tac Toe Game Implementation

## App.jsx
### Imports and Component Start
```jsx
import './App.css';
import { useState } from 'react';
import ThemeToggle from './ThemeToggle';
```
- **'./App.css'**: Brings in styles for the game board.
- **useState**: React hook used for managing component state.
- **ThemeToggle**: A separate component used to toggle light/dark theme.

### Component: Board
```jsx
export default function Board() {
```
- This is the main game component.
- Holds game logic, UI, and state.

### State Variables
```jsx
const [history, setHistory] = useState([Array(9).fill(null)]);
```
- Stores the entire history of board states (for time travel).
- Initially, it’s an array with 9 null values (empty board).

```jsx
const [currentStep, setCurrentStep] = useState(0);
```
- Tracks the current move index in the history.

```jsx
const [isXNext, setIsXNext] = useState(true);
```
- Tracks whether the next move is by 'X' or 'O'.

```jsx
const [theme, setTheme] = useState('light');
```
- Theme state: 'light' or 'dark'.

```jsx
const currentSquares = history[currentStep];
```
- Gets the board state at the current step.

### handleClick(i): Handles a square click
```jsx
function handleClick(i) {
  const nextHistory = history.slice(0, currentStep + 1);
  const latestSquares = nextHistory[nextHistory.length - 1];

  if (latestSquares[i] || calculateWinner(latestSquares)) return;

  const newSquares = latestSquares.slice();
  newSquares[i] = isXNext ? 'X' : 'O';

  setHistory([...nextHistory, newSquares]);
  setCurrentStep(nextHistory.length);
  setIsXNext(!isXNext);
}
```
- **slice(0, currentStep + 1)**: Discards any "future" steps if you time-traveled.
- **latestSquares**: Last known board state.
- If clicked square already filled or winner exists, exit.
- Otherwise:
  - Copy the board,
  - Update clicked cell with 'X' or 'O',
  - Add new board state to history,
  - Move to next step,
  - Flip isXNext.

### jumpTo(step): Time travel
```jsx
function jumpTo(step) {
  setHistory(prev => prev.slice(0, step + 1));
  setCurrentStep(step);
  setIsXNext(step % 2 === 0);
}
```
- Jumps to a specific step in the game.
- Recalculates whether it's X's or O's turn.
- Also removes future steps if jumping backward.

### restart(): Reset the game
```jsx
function restart() {
  setHistory([Array(9).fill(null)]);
  setCurrentStep(0);
  setIsXNext(true);
}
```
- Clears the board and restarts the game from scratch.

### toggleTheme(): Switch theme
```jsx
function toggleTheme() {
  setTheme(prev => (prev === 'light' ? 'dark' : 'light'));
}
```
- Toggles theme between light and dark.

### Game Status Logic
```jsx
const winner = calculateWinner(currentSquares);
let status;
if (winner) {
  status = "Winner: " + winner;
  alert(`Congratulations! ${winner} wins!`);
} else if (!currentSquares.includes(null)) {
  status = "Draw!!";
} else {
  status = "Next Player: " + (isXNext ? 'X' : 'O');
}
```
- Uses helper function `calculateWinner()` to check for win.
- If board full but no winner, it's a draw.
- Else, show which player's turn it is.

### Return JSX
```jsx
return (
  <div className={`board-container ${theme}`}>
    <ThemeToggle theme={theme} toggleTheme={toggleTheme} />

    <div className="board">
      <h2>{status}</h2>

      {[0, 3, 6].map(rowStart => (
        <div className="board-row" key={rowStart}>
          {Array(3).fill().map((_, idx) => (
            <Square
              key={rowStart + idx}
              value={currentSquares[rowStart + idx]}
              onSquareClick={() => handleClick(rowStart + idx)}
            />
          ))}
        </div>
      ))}

      <button onClick={restart}>Restart</button>

      <div className="history">
        <h3>Steps:</h3>
        {history.map((_, move) => (
          <button key={move} onClick={() => jumpTo(move)}>
            {move === 0 ? 'Go to game start' : `Step ${move}`}
          </button>
        ))}
      </div>
    </div>
  </div>
);
```
- Wraps everything in a div whose class depends on the theme.
- Uses:
  - `<ThemeToggle />`: For dark/light mode switch.
  - Game board: Created using nested loops.
  - Restart button.
  - Step history buttons (time travel).

### Square Component
```jsx
function Square({ value, onSquareClick }) {
  return (
    <button className="square" onClick={onSquareClick}>
      {value}
    </button>
  );
}
```
- Represents each cell of the Tic Tac Toe grid.
- Receives `value` ('X', 'O', or null) and `onClick` handler.

### calculateWinner Function
```jsx
function calculateWinner(squares) {
  const lines = [
    [0, 1, 2], [3, 4, 5], [6, 7, 8],
    [0, 3, 6], [1, 4, 7], [2, 5, 8],
    [0, 4, 8], [2, 4, 6],
  ];
  for (let [a, b, c] of lines) {
    if (squares[a] && squares[a] === squares[b] && squares[a] === squares[c]) {
      return squares[a];
    }
  }
  return null;
}
```
- Checks all winning combinations.
- If found, returns 'X' or 'O' as winner.
- Else returns null.

![alt text](<image.png>)

## ThemeToggle.jsx
### File: src/ThemeToggle.jsx
```jsx
import { FaSun, FaMoon } from 'react-icons/fa';

export default function ThemeToggle({ theme, toggleTheme }) {
  return (
    <div style={{ position: 'absolute', top: '10px', right: '20px' }}>
      {theme === 'light' ? (
        <FaMoon size={24} onClick={toggleTheme} style={{ cursor: 'pointer' }} />
      ) : (
        <FaSun size={24} onClick={toggleTheme} style={{ cursor: 'pointer' }} />
      )}
    </div>
  );
}
```

### Line-by-Line Explanation
#### Imports
```jsx
import { FaSun, FaMoon } from 'react-icons/fa';
```
- This imports two icons from the Font Awesome icon set:
  - `FaSun` → for light theme
  - `FaMoon` → for dark theme

#### Component Definition
```jsx
export default function ThemeToggle({ theme, toggleTheme }) {
```
- A functional component named `ThemeToggle`.
- Receives two props from `App.jsx`:
  - `theme`: current theme mode ('light' or 'dark')
  - `toggleTheme`: function to switch the theme

#### JSX Return (UI of ThemeToggle)
```jsx
<div style={{ position: 'absolute', top: '10px', right: '20px' }}>
```
- Places the icon at the top-right corner of the screen using inline styles.

#### Conditional Rendering
```jsx
{theme === 'light' ? (
  <FaMoon size={24} onClick={toggleTheme} style={{ cursor: 'pointer' }} />
) : (
  <FaSun size={24} onClick={toggleTheme} style={{ cursor: 'pointer' }} />
)}
```
- If `theme` is 'light', show Moon icon (to switch to dark).
- If `theme` is 'dark', show Sun icon (to switch to light).
- `onClick={toggleTheme}` → When icon is clicked, it changes the theme.
- `cursor: 'pointer'` → Changes mouse cursor to pointer on hover (UX improvement).