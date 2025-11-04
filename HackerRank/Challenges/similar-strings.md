# 🧩 Similar Strings

Two strings are said to be **similar** if they are composed of the same characters.

For example:

* `"abaca"` and `"cba"` are similar since both are composed of the characters `'a'`, `'b'`, and `'c'`.
* `"abaca"` and `"bcd"` are **not** similar since they do not share all of the same letters.

---

## 📝 Task

Given an array of strings `words` of length `n`, find the number of **pairs of strings** that are similar.

Two strings form a **similar pair** if:

* They are made up of the **same set of distinct characters**, and
* They occupy **different positions** in the array.

---

## ⚙️ Function Description

Complete the function `countSimilarPairs` in the editor below.

### Function Signature

```csharp
long countSimilarPairs(string[] words)
```

### Parameters

| Name    | Type       | Description                        |
| ------- | ---------- | ---------------------------------- |
| `words` | `string[]` | Array of lowercase English strings |

### Returns

| Type   | Description                            |
| ------ | -------------------------------------- |
| `long` | The number of pairs of similar strings |

---

## 📊 Constraints

* (1 \le n \le 10^5)
* The **sum of the lengths** of all strings ≤ (10^6)
* Each string contains only lowercase English letters (`'a'–'z'`)
* Execution time ≤ **3 seconds**
* Memory ≤ **512 MB**

---

## 💡 Explanation

For every group of similar strings (same character set),
if the group has **k** strings, the number of pairs is:

[
\frac{k \times (k - 1)}{2}
]

Sum this value for all groups.

---

## 💻 Sample Input 0

```
3
xyz
foo
of
```

## ✅ Sample Output 0

```
1
```

### Explanation

| Word | Distinct Characters | Normalized |
| ---- | ------------------- | ---------- |
| xyz  | x, y, z             | xyz        |
| foo  | f, o                | fo         |
| of   | f, o                | fo         |

Only `"foo"` and `"of"` are similar → **1 pair**

---

## 💻 Sample Input 1

```
5
ab
ba
abc
cab
c
```

## ✅ Sample Output 1

```
3
```

### Explanation

Groups of similar words:

| Key | Words    | Pairs |
| --- | -------- | ----- |
| ab  | ab, ba   | 1     |
| abc | abc, cab | 1     |
| c   | c        | 0     |

Total pairs = **2**
