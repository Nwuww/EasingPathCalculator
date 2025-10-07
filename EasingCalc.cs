using System;

namespace EasingPathPositionCalculator;

public enum EasingType
{
    Linear = 1,
    InSine = 2,
    OutSine = 3,
    InQuad = 4,
    OutQuad = 5,
    InOutQuad = 6,
    OutInQuad = 7,
    InCubic = 8,
    OutCubic = 9,
    InQuart = 10,
    OutQuart = 11,
    InQuint = 12,
    OutQuint = 13,
    InExpo = 14,
    OutExpo = 15,
    InCirc = 16,
    OutCirc = 17,
    InBack = 18,
    OutBack = 19,
    InOutBack = 20,
    OutInBack = 21,
    InElastic = 22,
    OutElastic = 23,
    InBounce = 24,
    OutBounce = 25,
    InOutBounce = 26,
    OutInBounce = 27
}

public class EasingCalc
{
    readonly static Func<double, double> sin = x => Math.Sin(x);
    readonly static Func<double, double> cos = x => Math.Cos(x);
    readonly static Func<double, double, double> pow = (x, y) => Math.Pow(x, y);
    readonly static Func<double, double> sqrt = x => Math.Sqrt(x);
    readonly static Func<double, double> asin = x => Math.Asin(x);
    readonly static Func<double, double> fabs = x => Math.Abs(x);

    public static double CalculateEasing(EasingType easingType, double t, double b, double c, double d)
    {
        return easingType switch
        {
            EasingType.Linear => Linear(t, b, c, d),
            EasingType.InSine => InSine(t, b, c, d),
            EasingType.OutSine => OutSine(t, b, c, d),
            EasingType.InQuad => InQuad(t, b, c, d),
            EasingType.OutQuad => OutQuad(t, b, c, d),
            EasingType.InOutQuad => InOutQuad(t, b, c, d),
            EasingType.OutInQuad => OutInQuad(t, b, c, d),
            EasingType.InCubic => InCubic(t, b, c, d),
            EasingType.OutCubic => OutCubic(t, b, c, d),
            EasingType.InQuart => InQuart(t, b, c, d),
            EasingType.OutQuart => OutQuart(t, b, c, d),
            EasingType.InQuint => InQuint(t, b, c, d),
            EasingType.OutQuint => OutQuint(t, b, c, d),
            EasingType.InExpo => InExpo(t, b, c, d),
            EasingType.OutExpo => OutExpo(t, b, c, d),
            EasingType.InCirc => InCirc(t, b, c, d),
            EasingType.OutCirc => OutCirc(t, b, c, d),
            EasingType.InBack => InBack(t, b, c, d),
            EasingType.OutBack => OutBack(t, b, c, d),
            EasingType.InOutBack => InOutBack(t, b, c, d),
            EasingType.OutInBack => OutInBack(t, b, c, d),
            EasingType.InElastic => InElastic(t, b, c, d),
            EasingType.OutElastic => OutElastic(t, b, c, d),
            EasingType.InBounce => InBounce(t, b, c, d),
            EasingType.OutBounce => OutBounce(t, b, c, d),
            EasingType.InOutBounce => InOutBounce(t, b, c, d),
            EasingType.OutInBounce => OutInBounce(t, b, c, d),
            _ => Linear(t, b, c, d)
        };
    }

    // Linear easing
    static double Linear(double t, double b, double c, double d)
    {
        c -= b;
        return c * t / d + b;
    }

    // Sine easing
    static double InSine(double t, double b, double c, double d)
    {
        c -= b;
        return -c * cos(t / d * (Math.PI / 2)) + c + b;
    }

    static double OutSine(double t, double b, double c, double d)
    {
        c -= b;
        return c * sin(t / d * (Math.PI / 2)) + b;
    }

    // Quadratic easing
    static double InQuad(double t, double b, double c, double d)
    {
        c -= b;
        return c * (t /= d) * t + b;
    }

    static double OutQuad(double t, double b, double c, double d)
    {
        c -= b;
        return -c * (t /= d) * (t - 2) + b;
    }

    static double InOutQuad(double t, double b, double c, double d)
    {
        c -= b;
        if ((t /= d / 2) < 1) return c / 2 * t * t + b;
        return -c / 2 * ((--t) * (t - 2) - 1) + b;
    }

    static double OutInQuad(double t, double b, double c, double d)
    {
        c -= b;
        return -c / 2 * (cos(Math.PI * t / d) - 1) + b;
    }

    // Cubic easing
    static double InCubic(double t, double b, double c, double d)
    {
        c -= b;
        return c * (t /= d) * t * t + b;
    }

    static double OutCubic(double t, double b, double c, double d)
    {
        c -= b;
        return c * ((t = t / d - 1) * t * t + 1) + b;
    }

    // Quartic easing
    static double InQuart(double t, double b, double c, double d)
    {
        c -= b;
        return c * (t /= d) * t * t * t + b;
    }

    static double OutQuart(double t, double b, double c, double d)
    {
        c -= b;
        return -c * ((t = t / d - 1) * t * t * t - 1) + b;
    }

    // Quintic easing
    static double InQuint(double t, double b, double c, double d)
    {
        c -= b;
        if ((t /= d / 2) < 1) return c / 2 * t * t * t * t + b;
        return -c / 2 * ((t -= 2) * t * t * t - 2) + b;
    }

    static double OutQuint(double t, double b, double c, double d)
    {
        c -= b;
        if ((t /= d / 2) < 1) return c / 2 * t * t * t + b;
        return c / 2 * ((t -= 2) * t * t + 2) + b;
    }

    // Exponential easing
    static double InExpo(double t, double b, double c, double d)
    {
        c -= b;
        return (t == 0) ? b : c * pow(2, 10 * (t / d - 1)) + b;
    }

    static double OutExpo(double t, double b, double c, double d)
    {
        c -= b;
        return (t == d) ? b + c : c * (-pow(2, -10 * t / d) + 1) + b;
    }

    // Circular easing
    static double InCirc(double t, double b, double c, double d)
    {
        c -= b;
        return -c * (sqrt(1 - (t /= d) * t) - 1) + b;
    }

    static double OutCirc(double t, double b, double c, double d)
    {
        c -= b;
        return c * sqrt(1 - (t = t / d - 1) * t) + b;
    }

    // Back easing
    static double InBack(double t, double b, double c, double d)
    {
        c -= b;
        double s = 1.70158;
        return c * (t /= d) * t * ((s + 1) * t - s) + b;
    }

    static double OutBack(double t, double b, double c, double d)
    {
        c -= b;
        double s = 1.70158;
        return c * ((t = t / d - 1) * t * ((s + 1) * t + s) + 1) + b;
    }

    static double InOutBack(double t, double b, double c, double d)
    {
        c -= b;
        double s = 1.70158;
        if ((t /= d / 2) < 1) return c / 2 * (t * t * (((s *= 1.525) + 1) * t - s)) + b;
        return c / 2 * ((t -= 2) * t * (((s *= 1.525) + 1) * t + s) + 2) + b;
    }

    static double OutInBack(double t, double b, double c, double d)
    {
        c -= b;
        if ((t /= d / 2) < 1) return -c / 2 * (sqrt(1 - t * t) - 1) + b;
        return c / 2 * (sqrt(1 - (t -= 2) * t) + 1) + b;
    }

    // Elastic easing
    static double InElastic(double t, double b, double c, double d)
    {
        c -= b;
        double s = 1.70158;
        double p = 0;
        double a = c;
        if (t == 0) return b;
        if ((t /= d) == 1) return b + c;
        if (p == 0) p = d * 0.3;
        if (a < fabs(c))
        {
            a = c;
            s = p / 4;
        }
        else s = p / (2 * Math.PI) * asin(c / a);
        return -(a * pow(2, 10 * (t -= 1)) * sin((t * d - s) * (2 * Math.PI) / p)) + b;
    }

    static double OutElastic(double t, double b, double c, double d)
    {
        c -= b;
        double s = 1.70158;
        double p = 0;
        double a = c;
        if (t == 0) return b;
        if ((t /= d) == 1) return b + c;
        if (p == 0) p = d * 0.3;
        if (a < fabs(c))
        {
            a = c;
            s = p / 4;
        }
        else s = p / (2 * Math.PI) * asin(c / a);
        return a * pow(2, -10 * t) * sin((t * d - s) * (2 * Math.PI) / p) + c + b;
    }

    // Bounce easing
    static double InBounce(double t, double b, double c, double d)
    {
        c -= b;
        return c - OutBounce(d - t, 0, c, d) + b;
    }

    static double OutBounce(double t, double b, double c, double d)
    {
        c -= b;
        if ((t /= d) < (1 / 2.75))
        {
            return c * (7.5625 * t * t) + b;
        }
        else if (t < (2 / 2.75))
        {
            return c * (7.5625 * (t -= (1.5 / 2.75)) * t + 0.75) + b;
        }
        else if (t < (2.5 / 2.75))
        {
            return c * (7.5625 * (t -= (2.25 / 2.75)) * t + 0.9375) + b;
        }
        else
        {
            return c * (7.5625 * (t -= (2.625 / 2.75)) * t + 0.984375) + b;
        }
    }

    static double InOutBounce(double t, double b, double c, double d)
    {
        c -= b;
        if (t < d / 2) return InBounce(t * 2, 0, c, d) * 0.5 + b;
        return OutBounce(t * 2 - d, 0, c, d) * 0.5 + c * 0.5 + b;
    }

    static double OutInBounce(double t, double b, double c, double d)
    {
        c -= b;
        if (t < d / 2) return OutBounce(t * 2, 0, c, d) * 0.5 + b;
        return InBounce(t * 2 - d, 0, c, d) * 0.5 + c * 0.5 + b;
    }
}