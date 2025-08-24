namespace NumberTheory;

public static class SieveOfEratosthenes
{
    public static IEnumerable<int> GetPrimeNumbersSequentialAlgorithm(int n)
    {
        if (n < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "The value must be greater than or equal to 1.");
        }

        return GetPrimeNumbersSequentialAlgorithmIterator(n);
    }

    public static IEnumerable<int> GetPrimeNumbersModifiedSequentialAlgorithm(int n)
    {
        if (n < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "The value must be greater than or equal to 1.");
        }

        return GetPrimeNumbersModifiedSequentialAlgorithmIterator(n);
    }

    public static IEnumerable<int> GetPrimeNumbersConcurrentDataDecomposition(int n)
    {
        if (n < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "The value must be greater than or equal to 1.");
        }

        return GetPrimeNumbersConcurrentDataDecompositionIterator(n);
    }

    public static IEnumerable<int> GetPrimeNumbersConcurrentBasicPrimesDecomposition(int n)
    {
        if (n < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "The value must be greater than or equal to 1.");
        }

        return GetPrimeNumbersConcurrentBasicPrimesDecompositionIterator(n);
    }

    public static IEnumerable<int> GetPrimeNumbersConcurrentWithThreadPool(int n)
    {
        if (n < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "The value must be greater than or equal to 1.");
        }

        return GetPrimeNumbersConcurrentWithThreadPoolIterator(n);
    }

    private static IEnumerable<int> GetPrimeNumbersSequentialAlgorithmIterator(int n)
    {
        if (n == 1)
        {
            yield break;
        }

        bool[] isPrime = new bool[n + 1];
        Array.Fill(isPrime, true);
        isPrime[0] = isPrime[1] = false;

        for (int p = 2; p * p <= n; p++)
        {
            if (isPrime[p])
            {
                for (int i = p * p; i <= n; i += p)
                {
                    isPrime[i] = false;
                }
            }
        }

        for (int p = 2; p <= n; p++)
        {
            if (isPrime[p])
            {
                yield return p;
            }
        }
    }

    private static IEnumerable<int> GetPrimeNumbersModifiedSequentialAlgorithmIterator(int n)
    {
        if (n == 1)
        {
            yield break;
        }

        int sqrtN = (int)Math.Sqrt(n);
        bool[] isPrime = new bool[n + 1];
        Array.Fill(isPrime, true);
        isPrime[0] = isPrime[1] = false;

        for (int p = 2; p * p <= sqrtN; p++)
        {
            if (isPrime[p])
            {
                for (int i = p * p; i <= sqrtN; i += p)
                {
                    isPrime[i] = false;
                }
            }
        }

        List<int> basePrimes = Enumerable.Range(2, sqrtN - 1).Where(i => isPrime[i]).ToList();

        for (int pIndex = 0; pIndex < basePrimes.Count; pIndex++)
        {
            int p = basePrimes[pIndex];
            for (int i = Math.Max(p * p, ((int)Math.Ceiling((double)sqrtN / p)) * p); i <= n; i += p)
            {
                isPrime[i] = false;
            }
        }

        for (int p = 2; p <= n; p++)
        {
            if (isPrime[p])
            {
                yield return p;
            }
        }
    }

    private static IEnumerable<int> GetPrimeNumbersConcurrentDataDecompositionIterator(int n)
    {
        if (n == 1)
        {
            yield break;
        }

        int sqrtN = (int)Math.Sqrt(n);
        bool[] isPrime = new bool[n + 1];
        Array.Fill(isPrime, true);
        isPrime[0] = isPrime[1] = false;

        for (int p = 2; p * p <= sqrtN; p++)
        {
            if (isPrime[p])
            {
                for (int i = p * p; i <= sqrtN; i += p)
                {
                    isPrime[i] = false;
                }
            }
        }

        List<int> basePrimes = Enumerable.Range(2, sqrtN - 1).Where(i => isPrime[i]).ToList();

        int rangeStart = sqrtN + 1;
        int rangeSize = n - sqrtN;
        int numCores = Environment.ProcessorCount;
        int chunkSize = (int)Math.Ceiling((double)rangeSize / numCores);
        bool[] segmentPrimes = new bool[rangeSize];
        Array.Fill(segmentPrimes, true);

        _ = Parallel.For(0, numCores, (i) =>
        {
            int start = rangeStart + (i * chunkSize);
            int end = Math.Min(start + chunkSize, n + 1);

            for (int j = 0; j < basePrimes.Count; j++)
            {
                int p = basePrimes[j];
                for (int k = Math.Max(p * p, ((int)Math.Ceiling((double)start / p)) * p); k < end; k += p)
                {
                    if (k - rangeStart >= 0 && k - rangeStart < segmentPrimes.Length)
                    {
                        segmentPrimes[k - rangeStart] = false;
                    }
                }
            }
        });

        foreach (int p in basePrimes)
        {
            yield return p;
        }

        for (int i = 0; i < segmentPrimes.Length; i++)
        {
            if (segmentPrimes[i])
            {
                yield return rangeStart + i;
            }
        }
    }

    private static IEnumerable<int> GetPrimeNumbersConcurrentBasicPrimesDecompositionIterator(int n)
    {
        if (n == 1)
        {
            yield break;
        }

        int sqrtN = (int)Math.Sqrt(n);
        bool[] isPrime = new bool[n + 1];
        Array.Fill(isPrime, true);
        isPrime[0] = isPrime[1] = false;

        for (int p = 2; p * p <= sqrtN; p++)
        {
            if (isPrime[p])
            {
                for (int i = p * p; i <= sqrtN; i += p)
                {
                    isPrime[i] = false;
                }
            }
        }

        List<int> basePrimes = Enumerable.Range(2, sqrtN - 1).Where(i => isPrime[i]).ToList();

        int rangeStart = sqrtN + 1;
        int rangeEnd = n + 1;
        bool[] segmentPrimes = new bool[rangeEnd - rangeStart];
        Array.Fill(segmentPrimes, true);
        int numCores = Environment.ProcessorCount;
        int chunkSize = (int)Math.Ceiling((double)basePrimes.Count / numCores);

        _ = Parallel.For(0, numCores, (i) =>
        {
            int startPrimeIndex = i * chunkSize;
            int endPrimeIndex = Math.Min(startPrimeIndex + chunkSize, basePrimes.Count);

            for (int j = startPrimeIndex; j < endPrimeIndex; j++)
            {
                int p = basePrimes[j];
                for (int k = Math.Max(p * p, ((int)Math.Ceiling((double)rangeStart / p)) * p); k < rangeEnd; k += p)
                {
                    if (k - rangeStart >= 0 && k - rangeStart < segmentPrimes.Length)
                    {
                        segmentPrimes[k - rangeStart] = false;
                    }
                }
            }
        });

        foreach (int p in basePrimes)
        {
            yield return p;
        }

        for (int i = 0; i < segmentPrimes.Length; i++)
        {
            if (segmentPrimes[i])
            {
                yield return rangeStart + i;
            }
        }
    }

    private static IEnumerable<int> GetPrimeNumbersConcurrentWithThreadPoolIterator(int n)
    {
        if (n == 1)
        {
            yield break;
        }

        int sqrtN = (int)Math.Sqrt(n);
        bool[] isPrime = new bool[n + 1];
        Array.Fill(isPrime, true);
        isPrime[0] = isPrime[1] = false;

        for (int p = 2; p * p <= sqrtN; p++)
        {
            if (isPrime[p])
            {
                for (int i = p * p; i <= sqrtN; i += p)
                {
                    isPrime[i] = false;
                }
            }
        }

        List<int> basePrimes = Enumerable.Range(2, sqrtN - 1).Where(i => isPrime[i]).ToList();

        int rangeStart = sqrtN + 1;
        int rangeEnd = n + 1;
        bool[] segmentPrimes = new bool[rangeEnd - rangeStart];
        Array.Fill(segmentPrimes, true);
        using var countdownEvent = new CountdownEvent(basePrimes.Count);

        foreach (int p in basePrimes)
        {
            _ = ThreadPool.QueueUserWorkItem(_ =>
            {
                for (int i = Math.Max(p * p, ((int)Math.Ceiling((double)rangeStart / p)) * p); i < rangeEnd; i += p)
                {
                    if (i - rangeStart >= 0 && i - rangeStart < segmentPrimes.Length)
                    {
                        segmentPrimes[i - rangeStart] = false;
                    }
                }

#pragma warning disable S1854 // Unused assignments should be removed
                _ = countdownEvent.Signal();
#pragma warning restore S1854 // Unused assignments should be removed
            });
        }

        countdownEvent.Wait();

        foreach (int p in basePrimes)
        {
            yield return p;
        }

        for (int i = 0; i < segmentPrimes.Length; i++)
        {
            if (segmentPrimes[i])
            {
                yield return rangeStart + i;
            }
        }
    }
}
