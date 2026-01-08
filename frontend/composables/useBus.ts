import { useEventBus } from '@vueuse/core'

const globalBus = useEventBus('global')

export const useGlobalBus = () => globalBus