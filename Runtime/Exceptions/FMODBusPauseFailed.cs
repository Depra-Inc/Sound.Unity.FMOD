// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System;
using FMOD;

namespace Depra.Sound.FMOD
{
	public sealed class FMODBusPauseFailed : Exception
	{
		public FMODBusPauseFailed(string path, bool paused, RESULT result) :
			base($"Failed to set paused to '{paused}' for FMOD bus '{path}': {result}") { }
	}
}
