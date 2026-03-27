function findLargest(arr) {
  if (arr.length == 0) return -1;

  let lrg = 0;
  for (let i = 0; i < arr.length; i++) {
    if (lrg < arr[i]) {
      lrg = arr[i];
    }
  }
  return lrg;
}

// const result=findLargest(arr)

// console.log(result)

function secondLargest(arr) {
  if (arr.length == 0) return -1;

  let larg = arr[0];
  let seclarg = arr[0];

  for (let i = 0; i < arr.length; i++) {
    if (larg < arr[i]) {
      seclarg = larg;
      larg = arr[i];
    } else if (seclarg < arr[i] && arr[i] != larg) {
      seclarg = arr[i];
    }
  }

  return seclarg;
}

// const result=secondLargest(arr)

// console.log(result)

// let arr = [0, 0, 1, 1, 2, 2, 2, 3, 4, 4, 5, 5, 5];

function removeDuplicate(arr) {
  if (arr.length === 0) return 0;
  let x = 0;

  for (let i = 1; i < arr.length; i++) {
    if (arr[x] != arr[i]) {
      arr[x + 1] = arr[i];
      x = x + 1;
    }
  }
  return x + 1;
}

// console.log(removeDuplicate(arr));

// let arr = [1, 2, 3, 4, 3, 5, 6, 3, 7, 3];

let val = 3;
function removeElement(arr, val) {
  let x = 0;
  for (let i = 0; i < arr.length; i++) {
    if (arr[i] != val) {
      arr[x] = arr[i];
      x++;
    }
  }
  return x;
}

// console.log(removeElement(arr, val));


// Input:
// let arr=[0,0,3,0,1,0,3,12]

// Output:
// [1,3,12,0,0]




function moveZeroes(arr){
    let x=0;
    for(let i=0;i<arr.length;i++){
        if(arr[i]!=0){
            arr[x]=arr[i];
            arr[i]=0;
            x++;
        }
    }

    return arr
}

// console.log(moveZeroes(arr))


// Input:  [1,1,1,2,2,3]
// Output: [1,1,2,2,3]


// move all negative numbers to left

// let arr=[1,-2,3,-4,5]


function moveNegative(arr){

     let x=0;

    for(let i=1;i<arr.length;i++){
        if(arr[i]<0){
            [arr[x],arr[i]]=[arr[i],arr[x]];
            x++;
        }
    }

    return arr;
}



// console.log(moveNegative(arr))


function sortArray(arr){
    let low = 0;
    let mid = 0;
    let high = arr.length - 1;

    while(mid <= high){
        if(arr[mid] === 0){
            [arr[low], arr[mid]] = [arr[mid], arr[low]];
            low++;
            mid++;
        }
        else if(arr[mid] === 1){
            mid++;
        }
        else if(arr[mid]===2){ // arr[mid] === 2
            mid++;
        }else {
            [arr[high],arr[mid]]=[]
        }
    }

    return arr;
}

let arr = [2,0,2,1,1,0,3];
console.log(sortArray(arr));
