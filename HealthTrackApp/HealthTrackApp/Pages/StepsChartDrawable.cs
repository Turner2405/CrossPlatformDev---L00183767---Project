using Microsoft.Maui.Graphics;

namespace HealthTrackApp.Pages;

public class StepsChartDrawable : IDrawable
{
    private readonly string[] days;
    private readonly double[] steps;

    public StepsChartDrawable(string[] days, double[] steps)
    {
        this.days = days;
        this.steps = steps;
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        float width = dirtyRect.Width;
        float height = dirtyRect.Height;

        float left = 48;
        float top = 10;
        float bottom = height - 30;
        float chartHeight = bottom - top;

        if (steps.Length == 0 || width <= left + 10 || chartHeight <= 0)
        {
            return;
        }

        float maxSteps = (float)Math.Max(
            5000,
            Math.Ceiling(steps.Max() / 5000) * 5000);

        float slotWidth = (width - left - 10) / steps.Length;
        float barWidth = slotWidth * 0.55f;

        canvas.FontSize = 10;
        canvas.FontColor = Color.FromArgb("#777777");

        for (int i = 0; i <= 5; i++)
        {
            float value = i * (maxSteps / 5);
            float y = bottom - (value / maxSteps) * chartHeight;

            canvas.DrawString(
                value.ToString("N0"),
                0, y - 7, left, 15,
                HorizontalAlignment.Left,
                VerticalAlignment.Center);
        }

        for (int i = 0; i < steps.Length; i++)
        {
            float barHeight = (float)(steps[i] / maxSteps) * chartHeight;

            float x = left + i * slotWidth
                + (slotWidth - barWidth) / 2;

            float y = bottom - barHeight;

            canvas.FillColor = Color.FromArgb("#00A6A6");

            if (barHeight > 0)
            {
                canvas.FillRoundedRectangle(
                    x, y, barWidth, barHeight, 5);
            }

            canvas.FontSize = steps.Length > 7 ? 9 : 10;

            canvas.DrawString(
                days[i],
                left + i * slotWidth,
                bottom + 5,
                slotWidth,
                20,
                HorizontalAlignment.Center,
                VerticalAlignment.Center);
        }
    }
}