const readline = require("readline");

const rl = readline.createInterface({
  input: process.stdin,
  output: process.stdout
});

function ask(question) {
  return new Promise(resolve => rl.question(question, ans => resolve(ans.trim())));
}

function getComputerChoice() {
  const choices = ["rock", "paper", "scissors"];
  return choices[Math.floor(Math.random() * choices.length)];
}

function determineWinner(player, computer) {
  if (player === computer) return "tie";
  if (
    (player === "rock" && computer === "scissors") ||
    (player === "paper" && computer === "rock") ||
    (player === "scissors" && computer === "paper")
  ) return "player";
  return "computer";
}

async function playRound(roundNum) {
  while (true) {
    let playerChoice = (await ask(`\nRound ${roundNum} - Enter rock, paper, or scissors: `)).toLowerCase();
    if (!["rock", "paper", "scissors"].includes(playerChoice)) {
      console.log("Invalid input. Please enter rock, paper, or scissors.");
      continue;
    }
    let computerChoice = getComputerChoice();
    console.log(`Computer chose: ${computerChoice}`);

    const winner = determineWinner(playerChoice, computerChoice);

    if (winner === "tie") {
      console.log("It's a tie.");
    } else if (winner === "player") {
      console.log("You win this round.");
    } else {
      console.log("Computer wins this round.");
    }
    return winner;
  }
}

async function playGame() {
  console.log("Welcome to Rock, Paper, Scissors!");

  let rounds;
  while (true) {
    const input = await ask("How many rounds would you like to play? (Choose an odd number like 3, 5, 7): ");
    rounds = parseInt(input);
    if (isNaN(rounds) || rounds <= 0 || rounds % 2 === 0) {
      console.log("Please enter a positive odd number (e.g., 3, 5, 7).");
    } else {
      break;
    }
  }

  let playerScore = 0;
  let computerScore = 0;

  for (let i = 1; i <= rounds; i++) {
    const result = await playRound(i);
    if (result === "player") playerScore++;
    else if (result === "computer") computerScore++;

    console.log(`Score => You: ${playerScore} | Computer: ${computerScore}`);
  }

  console.log("\nFinal Result:");
  if (playerScore > computerScore) {
    console.log("You are the final winner.");
  } else if (computerScore > playerScore) {
    console.log("Computer wins the game.");
  } else {
    console.log("It's a tie after all rounds.");

    const tieBreakerAnswer = await ask("Would you like to play a tie-breaker round? (yes/no): ");
    if (tieBreakerAnswer.toLowerCase() === "yes") {
      const tieResult = await playRound("Tie-Breaker");
      if (tieResult === "player") {
        console.log("You win the tie-breaker.");
      } else if (tieResult === "computer") {
        console.log("Computer wins the tie-breaker.");
      } else {
        console.log("Even the tie-breaker is a tie. Game ends in a draw.");
      }
    } else {
      console.log("Game ends in a tie.");
    }
  }

  rl.close();
}

playGame();
