// See https://aka.ms/new-console-template for more information
// Exercise 1 - Run Length Encoding
// Given a string, Your task is to  complete the function
// encode that returns the run length encoded string for the given string.
// eg if the input string is “wwwwaaadexxxxxx”, then the function should return “w4a3d1e1x6″.
// You are required to complete the function encode that takes only one argument the string which is to be encoded and returns the encoded string.
// Example 1:
// Input:
// str = aaaabbbccc
// Output: a4b3c3
// Explanation: a repeated 4 times
// consecutively b 3 times, c also 3
// times.
// Example 2:
// Input:
// str = abbbcdddd
// Output: a1b3c1d4
// Your Task:
// Complete the function encode() which takes a character array as a input parameter and returns the encoded string.
// You can use C# for this exercise and an IDE of your choice.
// Please review the exercise and let me know if you are willing to invest time in completing it, as well as your expected timeline for completion.
// Once we have this, we can align on your availability for a technical discussion with my colleagues.
// The session will be a 60–90-minute video call via Microsoft Teams with two colleagues from the Digital -  Innovation Development team. During the session, you’ll be expected to present your exercise to the technical interviewers and answer their questions.
// For this, we will need a GitHub link once you have completed the exercise.
using System.Text;

var inputString = "wwwwaaadexxxxxx";

if (string.IsNullOrEmpty(inputString))
{
    Console.WriteLine("Input string is empty.");
    return;
}

StringBuilder encodedString = new StringBuilder();
char current = inputString[0];
int count = 1;

for (int i = 1; i<inputString.Length; i++)
{
    if (inputString[i] == current)
    {
        count++;
    }
    else
    {
        encodedString.Append(current);
        encodedString.Append(count);
        current = inputString[i];
        count = 1;
    }
}
encodedString.Append(current);
encodedString.Append(count);

Console.WriteLine(encodedString.ToString());
