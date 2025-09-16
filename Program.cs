//*****************************************************************************
//** 2197. Replace Non-Coprime Numbers in Array                     leetcode **
//*****************************************************************************
//** A stack of flapjacks, tall and neat,                                    **
//** Each merge makes numbers softly meet.                                   **
//** From gcd to lcm they blend,                                             **
//** Till only coprime stacks remain at end.                                 **
//*****************************************************************************

/**
 * Note: The returned array must be malloced, assume caller calls free().
 */
static inline int gcd(int a, int b)
{
    while(b)
    {
        int t = a % b;
        a = b;
        b = t;
    }
    return a;
}

static inline long long lcm(int a, int b)
{
    return (long long)a / gcd(a, b) * b;
}

int* replaceNonCoprimes(int* nums, int numsSize, int* returnSize)
{
    int* flapjacks = (int*)malloc(numsSize * sizeof(int));
    int top = -1;

    for(int i = 0; i < numsSize; i++)
    {
        flapjacks[++top] = nums[i];

        while(top > 0)
        {
            int a = flapjacks[top-1];
            int b = flapjacks[top];
            int g = gcd(a, b);

            if(g == 1)
                break;

            long long merged = lcm(a, b);
            flapjacks[--top] = (int)merged;
        }
    }

    *returnSize = top + 1;
    return flapjacks;
}