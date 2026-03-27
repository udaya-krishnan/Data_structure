

arr=[0,0,1,1,1,2,2,3,4,4,5,5,5];

def findLargest(arr):
    if len(arr)==0:
        return -1;
    
    larg=arr[0]
    
    for num in arr:
        if larg<num :
            larg=num;
    
    return larg;


# result=findLargest(arr);

# print(result);


def secondLargest(arr):
    if len(arr)<2:
        return -1;

    larg=float('-inf');
    seclarg=float('-inf');

    for num in arr:
        if larg <num:
            seclarg=larg;
            larg=num;
        elif num>seclarg and num!=larg:
            seclarg=num;
    if seclarg==float('-inf'):
        return -1
    
    return seclarg


# result=secondLargest(arr);
# print(result);



def removeDuplicates(arr) :
    if len(arr) ==0 :
        return 0;

    x=0;
    for i in range(1,len(arr)) :
        if arr[x]!=arr[i] :
            arr[x+1]=arr[i];
            x=x+1;

    return x+1;


print(removeDuplicates(arr));



def removeElement(arr,val) :
    x=0;
    for i in range(len(arr)):
        if arr[i] !=val :
            arr[x]=arr[i];
            x=x+1;

    return x;






