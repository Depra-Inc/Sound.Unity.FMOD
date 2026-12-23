// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System;
using FMOD;

namespace Depra.Sound.FMOD
{
	public sealed class FMODBusStopFailed : Exception
	{
		public FMODBusStopFailed(string path, RESULT result) :
			base($"Failed to stop events of FMOD bus '{path}': {result}") { }
	}
}
