//*****************************************************************************
//** 3577. Count the Number of Computer Unlocking Permutations      leetcode **
//*****************************************************************************
//** This is where my poem lies                                              **
//** while my degree collects flies                                          **
//** Experience, Educations and Ability                                      **
//** Are unwanted frivolty                                                   **
//*****************************************************************************

int countPermutations(int* complexity, int complexitySize) {
    int mod = (int)1e9 + 7;
    long long ans = 1;
    for(int i = 1; i < complexitySize; i++)
    {
        if(complexity[i] <= complexity[0])
        {
            return 0;
        }
        ans = ans * i % mod;
    }
    return (int)ans;
}