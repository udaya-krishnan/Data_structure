## Write a function that return count of digits in a number



def countDigits(num) :
    if num==0:
        return 1;

    num=abs(num);
    count=0;
    while num>0:
        num=int(num/10);
        count=count+1
    return count


# num=23132

# print(countDigits(num))


## Palindrome numbers

def isPalindrome(num):
    if num<0 :
        return False;
    numCopy=num;
    rev=0;
    rem=0;

    while num>0 :
        rem=num%10;
        rev=(10*rev)+rem;
        num=int(num/10);
    return numCopy==rev

# num=123456

# print(isPalindrome(12321))




## Reverse Integer 



def reverseInt(num):
    rev=0;
    rem=0;
    negative=False;

    if num<0 :
        num=abs(num);
        negative=True;

    while num>0:
        rem=num%10;
        rev=(rev*10)+rem;
        num=int(num/10);

    if negative :
        return -rev;
    else :
        return rev;

