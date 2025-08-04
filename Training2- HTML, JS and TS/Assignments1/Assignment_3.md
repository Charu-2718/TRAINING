# JavaScript Assignment: Number Guessing Game 🎯

## Project Overview

You will create an interactive number guessing game that:

1. Generates a random number between 1-10
2. Prompts the user to guess the number
3. Provides feedback (too high, too low, or correct)
4. Keeps track of the number of attempts
5. Continues until the user guesses correctly
6. Displays a congratulatory message with the attempt count

## Requirements

### Basic HTML Structure

Create an HTML file with:

- Proper DOCTYPE declaration
- HTML, head, and body tags
- A title for your page
- An h1 heading that says "Guess the Number!"
- A script tag where you'll write your JavaScript

### JavaScript Functionality

#### 1. Random Number Generation

- Generate a random number between 1 and 10
- Store it in an appropriate variable
- **Hint**: Use `Math.random()` and `Math.floor()`
- **Debugging tip**: Use `console.log()` to display the secret number for testing

#### 2. Variable Setup

- Create variables to store:
  - The user's guess
  - The number of attempts
- Choose appropriate variable declarations (`let`, `const`, or `var`)

#### 3. Game Loop

Create a loop that:

- Continues until the user guesses correctly
- Prompts the user for input each iteration
- Converts the input to a number
- Increments the attempt counter
- **Hint**: Think about which type of loop is best when you don't know how many iterations you'll need

#### 4. Feedback System

Implement conditional logic to:

- Check if the guess is too high
- Check if the guess is too low
- Check if the guess is correct
- Handle invalid input (non-numbers)
- Display appropriate messages using `alert()`

#### 5. End Game Message

When the user guesses correctly:

- Display a success message
- Show the number of attempts it took
- Use template literals for dynamic messages

### Optional Enhancements

#### Performance-Based Messages

- Implement a switch statement to show different messages based on attempts:
  - 1 attempt: "Amazing! First try!"
  - 2-3 attempts: "Great job!"
  - 4+ attempts: "Good work!"

#### Additional Features (Choose one or more)

- Allow the user to play multiple rounds
- Add difficulty levels (different number ranges)
- Implement a maximum number of attempts
- Add a scoring system
