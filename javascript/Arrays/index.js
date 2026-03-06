
let arr=[2,3,4,7,2,9,8,5,9]

function findLargest(arr){

    if(arr.length==0)
        return -1;

    let lrg=0
    for(let i=0;i<arr.length;i++){

        if(lrg<arr[i]){
            lrg=arr[i]
        }
    }
    return lrg;

}

// const result=findLargest(arr)

// console.log(result)



function secondLargest(arr){
    if (arr.length==0)
         return -1;
    
    let larg=arr[0];
    let seclarg=arr[0]
    

    for(let i=0;i<arr.length;i++){

        if(larg<arr[i]){
            seclarg=larg;
            larg=arr[i]
        }else if (seclarg<arr[i] && arr[i]!=larg){
            seclarg=arr[i];
        }
    }

    return seclarg;
}


const result=secondLargest(arr)

console.log(result)



