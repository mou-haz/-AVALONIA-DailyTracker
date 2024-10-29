using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyTracker.Presentation.Controls.DatetimePicker;
//public class DatetimePickerWithCustomIcon
//{

//    private void InitializeClock()
//    {

//        const int length = 20;
//        const int handWidth = 2;

//        const int xCenter = 12;
//        const int yCenter = 12;

//        _hourFigure = ClockHand(xCenter, yCenter, length / 4, handWidth, (DateTime.Now.Hour > 11 ? DateTime.Now.Hour - 12 : DateTime.Now.Hour) / 12d * 360);
//        _minuteFigure = ClockHand(xCenter, yCenter, length / 2, handWidth, DateTime.Now.Minute / 60d * 360);

//        ClockGeometry = new PathGeometry()
//        {
//            Figures = new PathFigureCollection()
//            {
//                Silhoutte(xCenter,yCenter,length),
//                ClockCentre(xCenter,yCenter,handWidth),
//                _hourFigure,
//                _minuteFigure
//            }
//        };

//        var clockTimer = new DispatcherTimer
//        {
//            Interval = TimeSpan.FromMinutes(1)
//        };

//        clockTimer.Tick += (_, _) =>
//        {
//            var _newHourFigure = ClockHand(xCenter, yCenter, length / 4, handWidth, (DateTime.Now.Hour > 11 ? DateTime.Now.Hour - 12 : DateTime.Now.Hour) / 12d * 360);
//            _hourFigure.StartPoint = _newHourFigure.StartPoint;
//            _hourFigure.Segments = _newHourFigure.Segments;

//            var _newMinuteFigure = ClockHand(xCenter, yCenter, length / 2, handWidth, DateTime.Now.Minute / 60d * 360);
//            _minuteFigure.StartPoint = _newMinuteFigure.StartPoint;
//            _minuteFigure.Segments = _newMinuteFigure.Segments;
//        };

//        clockTimer.Start();
//    }

//    public Geometry ClockGeometry
//    {
//        get; set;
//    }

//    private PathFigure _hourFigure;
//    private PathFigure _minuteFigure;

//    //hour should be half length,
//    //minute 2 / 3 silhoutte

//    /*
//    M -0.375 -0.6495 l 5.1962 -3 a 0.75 0.75 60 0 1 0.75 1.299 l -5.1962 3 a 0.75 0.75 60 0 0 -0.75 -1.299 Z M -0.75 0 A 0.75 0.75 0 0 1 0.75 0 A 0.75 0.75 0 0 1 -0.75 0 Z
//    M 1.5 -10 C -4.022 -10 -8.5 -5.522 -8.5 0 S -4.022 10 1.5 10 S 11.5 5.522 11.5 0 S 7.022 -10 1.5 -10 Z */

//    static PathFigure Silhoutte(int xCenter, int yCenter, int width) => new()
//    {
//        StartPoint = new(xCenter - (width / 2), yCenter),

//        Segments = new PathSegmentCollection()
//            {
//                new ArcSegment()
//                {
//                    Size = new Windows.Foundation.Size(width / 2, width / 2),
//                    IsLargeArc = true,
//                    SweepDirection = SweepDirection.Clockwise,
//                    Point = new(xCenter + width / 2,yCenter + 0)
//                },

//                new ArcSegment()
//                {
//                    Size = new Windows.Foundation.Size(width / 2, width / 2),
//                    IsLargeArc = true,
//                    SweepDirection = SweepDirection.Clockwise,
//                    Point = new(xCenter -(width / 2),yCenter)
//                },
//            }
//    };

//    static PathFigure ClockCentre(int xCenter, int yCenter, int width) => new()
//    {
//        StartPoint = new(xCenter - (width / 2), yCenter),

//        Segments = new PathSegmentCollection()
//        {
//            new ArcSegment()
//            {
//                Size = new Windows.Foundation.Size(width / 2, width / 2),
//                IsLargeArc = true,
//                SweepDirection = SweepDirection.Counterclockwise,
//                Point = new(xCenter + width / 2, yCenter)
//            },

//            new ArcSegment()
//            {
//                Size = new Windows.Foundation.Size(width / 2, width / 2),
//                IsLargeArc = true,
//                SweepDirection = SweepDirection.Counterclockwise,
//                Point = new(xCenter -(width / 2), yCenter)
//            },
//        }
//    };

//    private static PathFigure ClockHand(int xCenter, int yCenter, int length, int width, double? rotationAngle = null)
//    {
//        return new()
//        {
//            StartPoint = GetPoint(xCenter - (width / 2), yCenter),

//            Segments = new PathSegmentCollection()
//            {
//                new LineSegment(){ Point = GetPoint(xCenter - (width / 2) ,yCenter - length) },

//                new ArcSegment()
//                {
//                    Size = new Size(width / 2, width / 2),
//                    IsLargeArc = true,
//                    SweepDirection = SweepDirection.Counterclockwise,
//                    Point = GetPoint(xCenter + (width / 2),yCenter  -length)
//                },

//                new LineSegment(){Point = GetPoint(xCenter + width / 2, yCenter) },

//                new ArcSegment()
//                {
//                    Size = new Size(width / 2, width / 2),
//                    IsLargeArc = true,
//                    SweepDirection = SweepDirection.Clockwise,
//                    Point = GetPoint(xCenter -(width / 2), yCenter)
//                    //the same starting point
//                },
//            }
//        };

//        Point GetPoint(int x, int y) => rotationAngle is null ? new(x, y) : RotatePoint(x, y, xCenter, yCenter, rotationAngle.Value);
//    }

//    private static Point RotatePoint(int pointX, int pointY, int centerX, int centerY, double angleInDegrees)
//    {
//        var angleInRadians = angleInDegrees * (Math.PI / 180);
//        var cosTheta = Math.Cos(angleInRadians);
//        var sinTheta = Math.Sin(angleInRadians);
//        return new Point
//        {
//            X = (cosTheta * (pointX - centerX)) -
//                (sinTheta * (pointY - centerY)) +
//                centerX,

//            Y = (sinTheta * (pointX - centerX)) +
//                (cosTheta * (pointY - centerY)) +
//                centerY
//        };
//    }

//    //private void ClockCanvas_Draw(CanvasControl sender, CanvasDrawEventArgs args)
//    //{
//    //    var session = args.DrawingSession;
//    //    var size = sender.Size;
//    //    var center = size.ToVector2() / 2;
//    //    var radius = Math.Min((float)size.Width, (float)size.Height) / 2;

//    //    // Draw the clock face
//    //    session.FillCircle(center, radius, ((SolidColorBrush)sender.Background).Color);

//    //    // Get the current time
//    //    var now = DateTime.Now;

//    //    var strokeStyle = new CanvasStrokeStyle
//    //    {
//    //        DashStyle = CanvasDashStyle.Solid,
//    //        DashCap = CanvasCapStyle.Round,
//    //        StartCap = CanvasCapStyle.Flat,
//    //        EndCap = CanvasCapStyle.Round
//    //    };

//    //    // Draw the hour hand
//    //    var hourHandLength = radius * 0.5f;
//    //    var hourHandEnd = center + hourHandLength * new Vector2((float)Math.Sin(now.Hour / 12.0 * 2 * Math.PI), -(float)Math.Cos(now.Hour / 12.0 * 2 * Math.PI));

//    //    session.DrawLine(center, hourHandEnd, ((SolidColorBrush)sender.Foreground).Color, 3, strokeStyle);

//    //    // Draw the minute hand
//    //    var minuteHandLength = radius * 0.8f;
//    //    var minuteHandEnd = center + minuteHandLength * new Vector2((float)Math.Sin(now.Minute / 60.0 * 2 * Math.PI), -(float)Math.Cos(now.Minute / 60.0 * 2 * Math.PI));
//    //    session.DrawLine(center, minuteHandEnd, ((SolidColorBrush)sender.Foreground).Color, 2f, strokeStyle);
//    //}
//}
