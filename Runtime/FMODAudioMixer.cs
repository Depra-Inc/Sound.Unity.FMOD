// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System.Collections.Generic;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using static Depra.Sound.FMOD.Module;
using Debug = UnityEngine.Debug;
using STOP_MODE = FMOD.Studio.STOP_MODE;

namespace Depra.Sound.FMOD
{
	/// <summary>Maps channels to FMOD bus paths, such as "bus:/SFX/Ambience".</summary>
	public sealed class FMODAudioMixer : RoutedAudioMixer<string>
	{
		public FMODAudioMixer(IReadOnlyDictionary<AudioChannelId, string[]> channels) : base(channels) { }

		protected override void SetRoutePaused(string route, bool paused)
		{
			// Resume can be called on application quit, when RuntimeManager is already destroyed.
			if ((paused || RuntimeManager.IsInitialized) && TryGetBus(route, out var bus))
			{
				LogFailure(bus.setPaused(paused), route);
			}
		}

		protected override void StopRoute(string route)
		{
			if (RuntimeManager.IsInitialized && TryGetBus(route, out var bus))
			{
				LogFailure(bus.stopAllEvents(STOP_MODE.IMMEDIATE), route);
			}
		}

		// RuntimeManager.GetBus throws when the bus is missing.
		private static bool TryGetBus(string path, out Bus bus) =>
			LogFailure(RuntimeManager.StudioSystem.getBus(path, out bus), path);

		private static bool LogFailure(RESULT result, string path)
		{
			if (result == RESULT.OK)
			{
				return true;
			}

			Debug.LogErrorFormat(LOG_FORMAT, $"Bus '{path}' failed with result: '{result}'");
			return false;
		}
	}
}
