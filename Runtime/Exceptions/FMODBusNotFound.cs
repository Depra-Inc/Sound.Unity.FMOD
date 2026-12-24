// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System;
using FMOD;

namespace Depra.Sound.FMOD
{
	public sealed class FMODBusNotFound : Exception
	{
		public FMODBusNotFound(string path, RESULT result) :
			base($"FMOD bus '{path}' not found: {result}") { }
	}
}
