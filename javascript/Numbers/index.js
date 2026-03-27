// Write a function that return count of digits in a number

function CountDigits(num) {
  if (num === 0) {
    return 1;
  }
  num = Math.abs(num);
  let count = 0;

  while (num > 0) {
    num = Math.floor(num / 10);
    count++;
  }

  return count;
}

// let num = -259892834;

// let result = CountDigits(num);

// console.log(result);

// Palindrome Number

function isPalindrome(num) {
  if (num < 0) {
    return false;
  }
  let rev = 0;
  let numCopy = num;
  let rem = 0;

  while (num > 0) {
    rem = num % 10;
    rev = 10 * rev + rem;
    num = Math.floor(num / 10);
  }

  return numCopy == rev ? true : false;
}

// let num = 12321;

// let result = isPalindrome(num);

// console.log(result);

//Reverse Integer

function reverseInt(num) {
  let rev = 0;
  let rem = 0;
  let negative = false;
  if (num < 0) {
    num = Math.abs(num);
    negative = true;
  }

  while (num > 0) {
    rem = num % 10;
    rev = rev * 10 + rem;
    num = Math.floor(num / 10);
  }

  return negative ? -rev : rev;
}

console.log(reverseInt(345));
