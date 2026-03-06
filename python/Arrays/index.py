

arr=[1,3,5,2,9,6,4,8,9];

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


result=secondLargest(arr);
print(result);


