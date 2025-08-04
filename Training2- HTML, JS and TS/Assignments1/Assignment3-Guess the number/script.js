let secretNumber;
let attempts;

function startGame() {
  secretNumber = Math.floor(Math.random() * 10) + 1;
  attempts = 0;
  document.getElementById('message').textContent = "";
  document.getElementById('guessInput').value = "";
  document.getElementById('attemptsInfo').textContent = "";
  document.getElementById('playAgainBtn').classList.add('hidden');
  console.log("Secret number (debug):", secretNumber); 
}

function checkGuess() {
  const guess = Number(document.getElementById('guessInput').value);
  const message = document.getElementById('message');

  if (!guess || guess < 1 || guess > 10) {
    message.textContent = " Enter a valid number between 1 and 10.";
    return;
  }

  attempts++;

  if (guess === secretNumber) {
    let feedback;
    switch (true) {
      case attempts === 1:
        feedback = "Amazing! First try!";
        break;
      case attempts <= 3:
        feedback = "Great job!";
        break;
      default:
        feedback = " Good work!";
        break;
    }

    message.textContent = `${feedback} You guessed it in ${attempts} attempt(s)! `;
    document.getElementById('playAgainBtn').classList.remove('hidden');
  } else if (guess < secretNumber) {
    message.textContent = "Too low! Try again.";
  } else {
    message.textContent = "Too high! Try again.";
  }

  document.getElementById('attemptsInfo').textContent = `Attempts: ${attempts}`;
}

startGame();
