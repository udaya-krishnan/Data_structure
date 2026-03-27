
#  * * * *
#  * * * *
#  * * * *
#  * * * *
n=4

for i in range(n):
    print("*" * n);


# *
# * *
# * * *
# * * * *


for i in range(1,n+1):
    print("*" * i);


# 1
# 12
# 123
# 1234

num=0
for i in range(1,n+1):
    num=(num*10)+i
    print(num);

# 1
# 22
# 333
# 4444

for i in range(1, n+1):
    for j in range(i):
        print(i, end="")
    print()



    #     *
    #    **
    #   ***
    #  ****
    # *****

for i in range(1, n+1):
    spaces = " " * (n-i)
    stars = "*" * i
    print(spaces + stars)


# 1
# 10
# 101
# 1010


for i in range(1,n+1):
   row=""
   for j in range(1,i+1):
       if j%2==0 :
           row=row+"0"
       else :
           row=row+"1"
   print(row)
           
    
