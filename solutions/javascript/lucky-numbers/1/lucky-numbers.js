// @ts-check

/**
 * Calculates the sum of the two input arrays.
 *
 * @param {number[]} array1
 * @param {number[]} array2
 * @returns {number} sum of the two arrays
 */
export function twoSum(array1, array2) {
  let leftSum = 0;
  let rightSum = 0;
  
  for (let n in array1) {
    leftSum += String(array1[n]);
  }

  for (let n in array2) {          
    rightSum += String(array2[n]); 
  }

  return Number(leftSum) + Number(rightSum) 
}

/**
 * Checks whether a number is a palindrome.
 *
 * @param {number} value
 * @returns {boolean} whether the number is a palindrome or not
 */
export function luckyNumber(value) {
  let strValue = String(value)
  let l = 0;
  let r = strValue.length - 1;

  while (l < r) {
    if (strValue[l] != strValue[r]) return false
    l += 1, r -= 1
  }
  return true
}

/**
 * Determines the error message that should be shown to the user
 * for the given input value.
 *
 * @param {string|null|undefined} input
 * @returns {string} error message
 */
export function errorMessage(input) {
  return !input ? 'Required field' : Number(input) ? '' : 'Must be a number besides 0'
}
