#!/usr/bin/env bash
set -euo pipefail

BROKER="${KAFKA_BROKER:-kafka:9092}"
TOPICS="${TOPICS:-matchmaking.request matchmaking.complete}"
PARTITIONS="${PARTITIONS:-3}"
REPLICATION="${REPLICATION:-1}"

TOPICS_CLI="/opt/bitnami/kafka/bin/kafka-topics.sh"  # <— absolute path

echo "[kafka-init] Waiting for Kafka at ${BROKER}..."
ok=0
for i in {1..120}; do
  if "${TOPICS_CLI}" --bootstrap-server "${BROKER}" --list >/dev/null 2>&1; then
    ok=1; break
  fi
  sleep 2
done

if [ "$ok" -ne 1 ]; then
  echo "[kafka-init] ERROR: broker not reachable at ${BROKER} after timeout."
  echo "[kafka-init] DNS check:"; getent hosts "$(echo "${BROKER}" | cut -d: -f1)" || true
  echo "[kafka-init] CLI exists?"; ls -l "${TOPICS_CLI}" || true
  echo "[kafka-init] Trying topics --list:"
  "${TOPICS_CLI}" --bootstrap-server "${BROKER}" --list || true
  exit 1
fi

echo "[kafka-init] Ensuring topics exist..."
for t in ${TOPICS}; do
  if "${TOPICS_CLI}" --bootstrap-server "${BROKER}" --describe --topic "${t}" >/dev/null 2>&1; then
    echo "[kafka-init] Topic ${t} exists."
  else
    echo "[kafka-init] Creating ${t} (partitions=${PARTITIONS}, rf=${REPLICATION})..."
    "${TOPICS_CLI}" --bootstrap-server "${BROKER}" --create \
      --topic "${t}" --partitions "${PARTITIONS}" --replication-factor "${REPLICATION}" || true
  fi
done

echo "[kafka-init] Done."
