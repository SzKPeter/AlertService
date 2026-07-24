# Understanding the Problem

## The requirement

Users need to set up alerts for important events in the world, including breaking news, market movements, and natural disasters. They should receive alerts by email or Slack. The solution must be open to additional notification channels in the future and must provide an admin view.

The requirement does not prescribe where events come from, what an alert looks like, how users choose what to follow, or what the admin is expected to manage. Those decisions are part of defining the proof of concept.

## Chosen interpretation

The proof of concept is an **internal, source-agnostic alerting engine**. It demonstrates the complete path from an incoming event to a user notification, without depending on live third-party data feeds.

Events will come from a synthetic feed for the demo. They will use a normalized format so future news, market, or disaster sources can provide events without changing the user-alerting experience.

Email and Slack are the initial notification channels. Slack will use an incoming webhook configured for a user’s alert rule; Slack OAuth is not part of this first demonstration.

## How users decide what to follow

The system uses a shared topic catalogue. A topic represents an alertable subject, such as *Earthquakes*, *Technology market movements*, or *Breaking geopolitical news*.

Topics are stored in the database and managed by administrators. An administrator can add and maintain the topics available to users. Users can browse the available topics, subscribe to the ones they care about, and choose Email, Slack, or both as their delivery destinations.

Topics make the demo simple and understandable: administrators define the shared alerting subjects, while users decide which of those subjects they want to receive.

## Core flow

```text
Administrator creates a topic
        ↓
User subscribes to that topic and selects Email and/or Slack
        ↓
A synthetic event enters the system
        ↓
The event is matched with the relevant topic and its subscribers
        ↓
Matching users receive a notification
        ↓
The user and administrator can see what was sent
```

For example, an administrator creates an **Earthquakes** topic. A user subscribes to it and provides a Slack webhook. When the synthetic feed produces an earthquake event that belongs to that topic, the system sends the user a Slack notification and records the result for the admin view.

## What the admin view is for

The admin view is both a topic-management interface and an operational view. It should allow an administrator to manage the available topics and understand the alerting activity: events received, topic subscriptions, and whether notifications were delivered successfully.

## Desired outcome for the PoC

The demonstration is successful when someone can create a topic as an administrator, subscribe to it as a user, generate a matching synthetic event, receive it in Slack or email, and verify the result in the admin view.

This proves the central product idea while keeping the system ready for future event sources and notification channels.
