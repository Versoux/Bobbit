// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later

// AI Generated

using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Bobbit.Behaviors;

public static class SmoothScrollBehavior
{ 
    private sealed class ScrollState
    {
        public double TargetOffset { get; set; }

        public Stopwatch Stopwatch { get; } = new();

        public EventHandler? RenderingHandler { get; set; }
    }

    private static readonly Dictionary<ScrollViewer, ScrollState> States = new();

    public static readonly DependencyProperty IsEnabledProperty =
        DependencyProperty.RegisterAttached(
            "IsEnabled",
            typeof(bool),
            typeof(SmoothScrollBehavior),
            new PropertyMetadata(false, OnIsEnabledChanged));

    public static void SetIsEnabled(
        DependencyObject element,
        bool value)
        => element.SetValue(IsEnabledProperty, value);

    public static bool GetIsEnabled(
        DependencyObject element)
        => (bool)element.GetValue(IsEnabledProperty);

    private static void OnIsEnabledChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not ScrollViewer scrollViewer)
            return;

        if ((bool)e.NewValue)
        {
            scrollViewer.PreviewMouseWheel += OnPreviewMouseWheel;
            States[scrollViewer] = new ScrollState();
        }
        else
        {
            scrollViewer.PreviewMouseWheel -= OnPreviewMouseWheel;

            StopAnimation(scrollViewer);
            States.Remove(scrollViewer);
        }
    }

    private static void OnPreviewMouseWheel(
        object sender,
        MouseWheelEventArgs e)
    {
        if (sender is not ScrollViewer scrollViewer)
            return;

        if (!States.TryGetValue(
                scrollViewer,
                out var state))
        {
            return;
        }

        // if the mouse is over another ScrollViewer, let that control handle the wheel event
        if (IsInsideAnotherScrollViewer(
                e.OriginalSource as DependencyObject,
                scrollViewer))
        {
            return;
        }

        // nothing to scroll
        if (scrollViewer.ScrollableHeight <= 0)
            return;

        e.Handled = true;

        double currentOffset =
            scrollViewer.VerticalOffset;

        // if animation is new,
        // synchronize the target with the actual position
        if (!state.Stopwatch.IsRunning)
            state.TargetOffset = currentOffset;

        // add this wheel movement to the target.
        state.TargetOffset -= e.Delta * 0.5;

        // keep the target within the valid range.
        state.TargetOffset = Math.Clamp(
            state.TargetOffset,
            0,
            scrollViewer.ScrollableHeight);

        if (!state.Stopwatch.IsRunning)
            StartAnimation(
                scrollViewer,
                state);
    }

    private static bool IsInsideAnotherScrollViewer(
        DependencyObject? source,
        ScrollViewer currentScrollViewer)
    {
        DependencyObject? element = source;

        while (element is not null)
        {
            if (element is ScrollViewer scrollViewer &&
                scrollViewer != currentScrollViewer)
            {
                return true;
            }

            element = GetParent(element);
        }

        return false;
    }

    private static DependencyObject? GetParent(
        DependencyObject element)
    {
        if (element is Visual ||
            element is Visual3D)
        {
            return VisualTreeHelper.GetParent(element);
        }

        if (element is FrameworkContentElement contentElement)
            return contentElement.Parent;

        return null;
    }

    private static void StartAnimation(
        ScrollViewer scrollViewer,
        ScrollState state)
    {
        state.Stopwatch.Restart();

        EventHandler handler = null!;

        handler = (_, _) =>
        {
            AnimateScroll(
                scrollViewer,
                state);
        };

        state.RenderingHandler = handler;

        CompositionTarget.Rendering += handler;
    }

    private static void StopAnimation(
        ScrollViewer scrollViewer)
    {
        if (!States.TryGetValue(
                scrollViewer,
                out var state))
        {
            return;
        }

        if (state.RenderingHandler is not null)
        {
            CompositionTarget.Rendering -=
                state.RenderingHandler;

            state.RenderingHandler = null;
        }

        state.Stopwatch.Stop();
    }

    private static void AnimateScroll(
        ScrollViewer scrollViewer,
        ScrollState state)
    {
        double current =
            scrollViewer.VerticalOffset;

        double target =
            state.TargetOffset;

        double distance =
            target - current;

        // Close enough to the target.
        if (Math.Abs(distance) < 0.5)
        {
            scrollViewer.ScrollToVerticalOffset(target);

            StopAnimation(scrollViewer);
            return;
        }

        // measure the time since the previous frame
        double elapsedSeconds =
            state.Stopwatch.Elapsed.TotalSeconds;

        // exponential smoothing
        //
        // 8  = slower / floatier
        // 12 = balanced
        // 15 = snappier
        // 18 = very snappy
        double smoothing =
            1.0 - Math.Exp(
                -12.0 * elapsedSeconds);

        state.Stopwatch.Restart();

        double newOffset =
            current +
            distance * smoothing;

        scrollViewer.ScrollToVerticalOffset(
            newOffset);
    }
}