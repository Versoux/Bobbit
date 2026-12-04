// Copyright (C) 2026 Bobbit contributors
// SPDX-License-Identifier: GPL-3.0-or-later
 
//AI Generated

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Bobbit.Behaviors;

public static class SmoothListViewBehavior
{
    public static readonly DependencyProperty IsEnabledProperty =
        DependencyProperty.RegisterAttached(
            "IsEnabled",
            typeof(bool),
            typeof(SmoothListViewBehavior),
            new PropertyMetadata(false, OnIsEnabledChanged));

    public static void SetIsEnabled(
        DependencyObject element, bool value)
        => element.SetValue(IsEnabledProperty, value);

    public static bool GetIsEnabled(
        DependencyObject element)
        => (bool)element.GetValue(IsEnabledProperty);

    private static void OnIsEnabledChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not ListView listView)
            return;

        if ((bool)e.NewValue)
            listView.Loaded += OnLoaded;
        else
            listView.Loaded -= OnLoaded;
    }

    private static void OnLoaded(
        object sender, RoutedEventArgs e)
    {
        if (sender is not ListView listView)
            return;

        listView.ApplyTemplate();

        var scrollViewer =
            FindVisualChild<ScrollViewer>(listView);

        if (scrollViewer is not null)
        {
            ScrollViewer.SetCanContentScroll(
                scrollViewer, false);

            SmoothScrollBehavior.SetIsEnabled(
                scrollViewer, true);
        }
    }

    private static T? FindVisualChild<T>(
        DependencyObject parent)
        where T : DependencyObject
    {
        for (int i = 0;
             i < VisualTreeHelper.GetChildrenCount(parent);
             i++)
        {
            var child =
                VisualTreeHelper.GetChild(parent, i);

            if (child is T result)
                return result;

            var descendant =
                FindVisualChild<T>(child);

            if (descendant is not null)
                return descendant;
        }

        return null;
    }
}