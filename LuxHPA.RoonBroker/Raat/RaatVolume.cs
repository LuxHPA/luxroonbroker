// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// The volume of a player
/// </summary>
/// <param name="Value">The volume, from 0 to 100</param>
/// <param name="IsMuted">True when muted</param>
public sealed record RaatVolume(int Value, bool IsMuted);
