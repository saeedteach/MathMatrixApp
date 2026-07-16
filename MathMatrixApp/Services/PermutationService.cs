// Services/PermutationService.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace MathMatrixApp.Services;

public class PermutationService
{
    /// <summary>
    /// تولید تمام جایگشت‌های یک رشته
    /// </summary>
    public List<string> GetAllPermutations(string input)
    {
        var result = new List<string>();
        if (string.IsNullOrEmpty(input)) return result;

        GeneratePermutations(input.ToCharArray(), 0, result);
        return result.Distinct().ToList();
    }

    private void GeneratePermutations(char[] chars, int index, List<string> result)
    {
        if (index == chars.Length)
        {
            result.Add(new string(chars));
            return;
        }

        var used = new HashSet<char>();
        for (int i = index; i < chars.Length; i++)
        {
            if (used.Contains(chars[i])) continue;
            used.Add(chars[i]);

            (chars[index], chars[i]) = (chars[i], chars[index]);
            GeneratePermutations(chars, index + 1, result);
            (chars[index], chars[i]) = (chars[i], chars[index]);
        }
    }

    /// <summary>
    /// تولید جایگشت‌های r تایی از یک رشته
    /// </summary>
    public List<string> GetPermutations(string input, int r)
    {
        var result = new List<string>();
        if (string.IsNullOrEmpty(input) || r <= 0 || r > input.Length)
            return result;

        var chars = input.ToCharArray();
        GeneratePermutationsOfLength(chars, 0, r, new char[r], result);
        return result.Distinct().ToList();
    }

    private void GeneratePermutationsOfLength(char[] chars, int start, int r, char[] current, List<string> result)
    {
        if (start == r)
        {
            result.Add(new string(current));
            return;
        }

        var used = new HashSet<char>();
        for (int i = 0; i < chars.Length; i++)
        {
            if (used.Contains(chars[i])) continue;
            used.Add(chars[i]);

            current[start] = chars[i];
            (chars[i], chars[chars.Length - 1]) = (chars[chars.Length - 1], chars[i]);

            GeneratePermutationsOfLength(chars, start + 1, r, current, result);

            (chars[i], chars[chars.Length - 1]) = (chars[chars.Length - 1], chars[i]);
        }
    }

    /// <summary>
    /// تولید ترکیب‌های r تایی از یک رشته
    /// </summary>
    public List<string> GetCombinations(string input, int r)
    {
        var result = new List<string>();
        if (string.IsNullOrEmpty(input) || r <= 0 || r > input.Length)
            return result;

        GenerateCombinations(input.ToCharArray(), 0, r, new char[r], 0, result);
        return result;
    }

    private void GenerateCombinations(char[] chars, int start, int r, char[] current, int currentIndex, List<string> result)
    {
        if (currentIndex == r)
        {
            result.Add(new string(current));
            return;
        }

        for (int i = start; i < chars.Length; i++)
        {
            current[currentIndex] = chars[i];
            GenerateCombinations(chars, i + 1, r, current, currentIndex + 1, result);
        }
    }
}