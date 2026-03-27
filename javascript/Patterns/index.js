// * * * *
// * * * *
// * * * *
// * * * *

let n=5;
for(let i =0;i<4;i++){
    let row="";
    for(let j=0;j<4;j++){
        row+="*";
    }
    // console.log(row)
    
}

// *
// **
// ***
// ****

for(let i =0;i<n;i++){
    let row="";
    for(let j=0;j<=i;j++){
        row+="*";
    }
    // console.log(row);
}

// 1
// 12
// 123
// 1234


for (let i=1;i<n+1;i++){
      let row=0
    for(let j=1;j<=i;j++){
        
            row=(row*10)+j
    }
    // console.log(row)
    
}


// 1
// 22
// 333
// 4444

for (let i=1;i<n;i++){
    let row=0
    for(let j=1;j<=i;j++){
        row=(row*10+i)     
    }
    // console.log(row);
}

//     *
//    **
//   ***
//  ****
// *****

let num=5
for(let i=1;i<n;i++){
    let row=""
    for(let j=1;j<=n;j++){
        if(j>=num){
            row=row+"*";
            
        }else{
            row=row+" ";
        }
    }
    num--;
    // console.log(row)
}


// 1
// 10
// 101
// 1010
// 101010


for(let i=1;i<n;i++){
    let row="";
    for(let j=1;j<=i;j++){
        if(j%2==0){
            row+="0"
        }else{
            row+="1"
        }
    }
    console.log(row)
}
